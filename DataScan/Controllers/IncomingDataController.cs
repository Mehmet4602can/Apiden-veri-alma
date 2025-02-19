using DataScan.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

public class IncomingDataController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly DataScanDbContext _context;

    public IncomingDataController(HttpClient httpClient, DataScanDbContext context)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));  // Null kontrolü
        _context = context ?? throw new ArgumentNullException(nameof(context));  // Null kontrolü
    }

    public async Task<IActionResult> FetchAndSaveData()
    {
        try
        {
            var response = await _httpClient.GetStringAsync("https://json-placeholder.mock.beeceptor.com/posts");
            Console.WriteLine(response);
            if (string.IsNullOrEmpty(response))
            {
                return BadRequest("API'den veri alınamadı.");
            }

            var data = JsonSerializer.Deserialize<List<IncomingData>>(response);

            if (data == null || !data.Any())
            {
                return BadRequest("Boş veri alındı.");
            }

            foreach (var incomingData in data)
            {
                if (!_context.IncomingData.Any(a => a.Id == incomingData.Id))
                {
                    DateTime bgz = DateTime.UtcNow;
                    _context.IncomingData.AddRange(incomingData);
                    DateTime bşz = DateTime.UtcNow;
                    Console.WriteLine($" Veri tabanına kayıt süresi = {bşz - bgz}");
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
            var data = _context.IncomingData.ToList();  // Veritabanından verileri al
            return Json(data);  // JSON formatında geri dön
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Hata oluştu: {ex.Message}");
        }
    }

    public IActionResult Index()
    {
        var data = _context.IncomingData.ToList();
        return View(data);
    }
}