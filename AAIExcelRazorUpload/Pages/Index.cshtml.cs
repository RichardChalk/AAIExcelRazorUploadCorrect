// Pages/Index.cshtml.cs
using _02AAIExcelRazor.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OpenAI.Chat;

namespace _02AAIExcelRazor.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty] public IFormFile FileUpload { get; set; }
        [BindProperty] public string UploadedFileName { get; set; }
        [BindProperty] public string UserQuestion { get; set; }
        public string ChatResponse { get; set; }

        private readonly GameDataService _gameDataService;
        private readonly ChatClient _chatClient;
        private readonly List<ChatMessage> _messages = new();

        public IndexModel(GameDataService gameDataService, ChatClientService chatClientService)
        {
            _gameDataService = gameDataService;
            _chatClient = chatClientService.GetJChatClient();

            // Bas-systemprompt (återanvänds vid varje fråga)
            _messages.Add(new SystemChatMessage(
                "Du är en hjälpsam assistent som analyserar JSON-data från en uppladdad Excel-fil."
            ));
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostUploadAsync()
        {
            if (FileUpload?.Length > 0)
            {
                var dir = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
                Directory.CreateDirectory(dir);

                UploadedFileName = FileUpload.FileName;
                var path = Path.Combine(dir, UploadedFileName);

                using var fs = System.IO.File.Create(path);
                await FileUpload.CopyToAsync(fs);
            }

            // Behåll filnamnet över nästa POST
            TempData["UploadedFileName"] = UploadedFileName;
            return Page();
        }

        public async Task<IActionResult> OnPostAskAsync()
        {
            // Hämta filnamnet från bunden egenskap eller TempData
            var fileName = UploadedFileName ?? TempData.Peek("UploadedFileName") as string;
            if (string.IsNullOrWhiteSpace(fileName))
            {
                ModelState.AddModelError(string.Empty, "Ingen fil uppladdad ännu.");
                return Page();
            }

            var path = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", fileName);
            if (!System.IO.File.Exists(path))
            {
                ModelState.AddModelError(string.Empty, $"Kunde inte hitta filen: {path}");
                return Page();
            }

            var json = _gameDataService.GetJsonData(path);

            // Återanvänd systemprompten + lägg till frågan
            var msgs = new List<ChatMessage>(_messages)
            {
                new SystemChatMessage($"Här är JSON-datan som ska analyseras:\n{json}"),
                new UserChatMessage(UserQuestion)
            };

            var resp = await _chatClient.CompleteChatAsync(msgs);
            ChatResponse = resp.Value.Content[0].Text;

            // Behåll filnamnet för ytterligare frågor
            UploadedFileName = fileName;
            TempData["UploadedFileName"] = fileName;

            return Page();
        }
    }
}
