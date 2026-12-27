using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        [HttpGet]
        public IActionResult Start(int advertisementId)
        {
            if (User.Identity?.IsAuthenticated != true)
                return RedirectToAction("Login", "Account");

            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdValue, out var currentUserId))
                return RedirectToAction("Login", "Account");

            var advertisement = _context.Advertisements
                .AsNoTracking()
                .FirstOrDefault(a => a.Id == advertisementId);

            if (advertisement == null)
                return NotFound();

            if (advertisement.UserId == currentUserId)
                return RedirectToAction("Details", "Advertisements",
                    new { id = advertisementId });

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

            return RedirectToAction(nameof(Index), new { id = conversation.Id });
        }

        [HttpGet]
        public IActionResult Index(int? id)
        {
            if (User.Identity?.IsAuthenticated != true)
                return RedirectToAction("Login", "Account");

            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdValue, out var currentUserId))
                return RedirectToAction("Login", "Account");

            var conversations = _context.Conversations
                .AsNoTracking()
                .Include(c => c.Messages)
                    .ThenInclude(m => m.Sender)
                .Include(c => c.Buyer)
                .Include(c => c.Seller)
                .Include(c => c.Advertisement)
                .Where(c => c.BuyerId == currentUserId ||
                            c.SellerId == currentUserId)
                .OrderByDescending(c => c.Messages.Any()
                    ? c.Messages.Max(m => m.CreatedAt)
                    : c.CreatedAt)
                .ToList();

            Conversation? selectedConversation = null;

            if (id.HasValue)
            {
                selectedConversation = conversations
                    .FirstOrDefault(c => c.Id == id.Value);

                if (selectedConversation == null)
                    return NotFound();

                var unreadMessages = _context.Messages
                    .Where(m => m.ConversationId == selectedConversation.Id &&
                                m.SenderId != currentUserId &&
                                !m.IsRead)
                    .ToList();

                foreach (var message in unreadMessages)
                    message.IsRead = true;

                if (unreadMessages.Count > 0)
                    _context.SaveChanges();
            }

            ViewBag.SelectedConversation = selectedConversation;
            return View(conversations);
        }

        [HttpGet]
        public IActionResult Conversation(int id)
        {
            if (User.Identity?.IsAuthenticated != true)
                return RedirectToAction("Login", "Account");

            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdValue, out var currentUserId))
                return RedirectToAction("Login", "Account");

            var isParticipant = _context.Conversations.Any(c =>
                c.Id == id &&
                (c.BuyerId == currentUserId || c.SellerId == currentUserId));

            if (!isParticipant)
                return NotFound();

            return RedirectToAction(nameof(Index), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendMessage(int conversationId, string text)
        {
            if (User.Identity?.IsAuthenticated != true)
                return RedirectToAction("Login", "Account");

            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdValue, out var currentUserId))
                return RedirectToAction("Login", "Account");

            var conversation = _context.Conversations.FirstOrDefault(c =>
                c.Id == conversationId &&
                (c.BuyerId == currentUserId || c.SellerId == currentUserId));

            if (conversation == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(text))
                return RedirectToAction(nameof(Index), new { id = conversationId });

            text = text.Trim();
            if (text.Length > 2000)
                text = text[..2000];

            var message = new Message
            {
                ConversationId = conversationId,
                SenderId = currentUserId,
                Text = text,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            _context.Messages.Add(message);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index), new { id = conversationId });
        }
    }
}