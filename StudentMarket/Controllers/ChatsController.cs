using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using StudentMarket.Data;
using StudentMarket.Models;
using System.Security.Claims;

namespace StudentMarket.Controllers
{
    public class ChatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChatsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Start(int advertisementId)
        {
            if (!User.Identity!.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var advertisement = _context.Advertisements
                .FirstOrDefault(a => a.Id == advertisementId);

            if (advertisement == null)
                return NotFound();

            // جلوگیری از چت با خودت
            if (advertisement.UserId == currentUserId)
                return RedirectToAction("Details", "Advertisements",
                    new { id = advertisementId });

            // آیا قبلاً گفتگو وجود دارد؟
            var conversation = _context.Conversations.FirstOrDefault(c =>
                c.AdvertisementId == advertisementId &&
                c.SellerId == advertisement.UserId &&
                c.BuyerId == currentUserId);

            if (conversation == null)
            {
                conversation = new Conversation
                {
                    AdvertisementId = advertisementId,
                    SellerId = advertisement.UserId,
                    BuyerId = currentUserId,
                    CreatedAt = DateTime.Now
                };

                _context.Conversations.Add(conversation);
                _context.SaveChanges();
            }

            return RedirectToAction("Index", new { id = conversation.Id });
        }
        // لیست گفتگوهای کاربر
        public IActionResult Index(int? id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var me = _context.Users.FirstOrDefault(x => x.Id == userId);

            if (me != null)
            {
                me.LastSeen = DateTime.Now;
                _context.SaveChanges();
            }
            if (!User.Identity!.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            int currentUserId =
                int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var conversations = _context.Conversations
                .Include(c => c.Messages)
                    .ThenInclude(m => m.Sender)
                .Include(c => c.Buyer)
                .Include(c => c.Seller)
                .Include(c => c.Advertisement)
                .Where(c => c.BuyerId == currentUserId ||
                            c.SellerId == currentUserId)
                .ToList();

            Conversation? selectedConversation;

            if (id.HasValue)
            {
                selectedConversation = conversations
                    .FirstOrDefault(c => c.Id == id.Value);
                if (selectedConversation != null)
                {
                    foreach (var msg in selectedConversation.Messages)
                    {
                        if (msg.SenderId != currentUserId && !msg.IsRead)
                        {
                            msg.IsRead = true;
                        }
                    }

                    _context.SaveChanges();
                }
            }
            else
            {
                selectedConversation = conversations
                    .OrderByDescending(c =>
                        c.Messages.Any()
                            ? c.Messages.Max(m => m.CreatedAt)
                            : c.CreatedAt)
                    .FirstOrDefault();
            }

            ViewBag.SelectedConversation = selectedConversation;
            if (selectedConversation != null)
            {
           

                var unreadMessages = _context.Messages
                    .Where(x =>
                        x.ConversationId == selectedConversation.Id &&
                        x.SenderId != currentUserId &&
                        !x.IsRead)
                    .ToList();

                foreach (var item in unreadMessages)
                {
                    item.IsRead = true;
                }

                _context.SaveChanges();
            }
            return View(conversations);
        }
        // صفحه گفتگو
        public IActionResult Conversation(int id)
        {
            var conversation = _context.Conversations
                .Include(c => c.Advertisement)
                .Include(c => c.Seller)
                .Include(c => c.Buyer)
                .Include(c => c.Messages)
                    .ThenInclude(m => m.Sender)
                .FirstOrDefault(c => c.Id == id);

            if (conversation == null)
                return NotFound();

            return View(conversation);
        }
        [HttpPost]
        public IActionResult SendMessage(int conversationId, string text)
        {
            

            if (!User.Identity!.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(text))
                return RedirectToAction("Conversation", new { id = conversationId });

            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var message = new Message
            {
                ConversationId = conversationId,
                SenderId = currentUserId,
                Text = text,
                CreatedAt = DateTime.Now
            };

            _context.Messages.Add(message);
            _context.SaveChanges();

            return RedirectToAction("Index", new { id = conversationId });
        }
    }
}