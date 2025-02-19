using DataScan.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

public class IncomingDataCommentsController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly DataScanDbContext _context;

    public IncomingDataCommentsController(HttpClient httpClient, DataScanDbContext context)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));  // Null kontrolü
        _context = context ?? throw new ArgumentNullException(nameof(context));  // Null kontrolü
    }

    public async Task<IActionResult> FetchAndSaveData()
    {
        try
        {
            var response = await _httpClient.GetStringAsync("https://json-placeholder.mock.beeceptor.com/comments");
            Console.WriteLine(response);
            if (string.IsNullOrEmpty(response))
            {
                return BadRequest("API'den veri alınamadı.");
            }

            var data = JsonSerializer.Deserialize<List<IncomingDataComments>>(response);

            if (data == null || !data.Any())
            {
                return BadRequest("Boş veri alındı.");
            }

            foreach (var incomingData in data)
            {
                if(!_context.IncomingDataComments.Any(a => a.Id == incomingData.Id))
                {
                    _context.IncomingDataComments.AddRange(incomingData);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Hata oluştu: {ex.Message} - İç Hata: {ex.InnerException?.Message}");
        }
    }


    [HttpGet]
    public IActionResult GetIncomingData()
    {
        try
        {
            var data = _context.IncomingDataComments.ToList();  // Veritabanından verileri al
            return Json(data);  // JSON formatında geri dön
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Hata oluştu: {ex.Message}");
        }
    }

    public IActionResult Index()
    {
        var data = _context.IncomingDataComments.ToList();
        return View(data);
    }
}