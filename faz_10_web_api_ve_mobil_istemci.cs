// =======================================================
// Faz 10 – Web API ve Mobil İstemci
// =======================================================

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Accounting.Domain;
using Accounting.Application;
using Accounting.Infrastructure;

namespace Accounting.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JournalController : ControllerBase
    {
        private readonly JournalService _journalService;

        public JournalController(JournalService journalService)
        {
            _journalService = journalService;
        }

        [HttpPost("create")]
        public IActionResult Create([FromBody] JournalEntryDto dto)
        {
            try
            {
                var lines = dto.Lines.Select(l => new JournalLine(l.AccountId, new Money(l.Debit, l.Currency), new Money(l.Credit, l.Currency), l.Description)).ToList();
                _journalService.CreateJournalEntry(dto.CompanyId, dto.EntryDate, dto.Description, lines);
                return Ok(new { message = "Journal Entry created" });
            }
            catch(Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("post/{id}")]
        public IActionResult Post(Guid id)
        {
            try
            {
                _journalService.PostJournalEntry(id);
                return Ok(new { message = "Journal Entry posted" });
            }
            catch(Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }

    public class JournalEntryDto
    {
        public Guid CompanyId { get; set; }
        public DateTime EntryDate { get; set; }
        public string Description { get; set; }
        public List<JournalLineDto> Lines { get; set; }
    }

    public class JournalLineDto
    {
        public Guid AccountId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string Currency { get; set; }
        public string Description { get; set; }
    }
}

// ---------------------------
// Mobil İstemci Örneği (Xamarin / MAUI / .NET 7)
// ---------------------------
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Accounting.MobileClient
{
    public class JournalApiClient
    {
        private readonly HttpClient _client;
        public JournalApiClient(HttpClient client) => _client = client;

        public async Task CreateJournalAsync(JournalEntryDto dto)
        {
            var response = await _client.PostAsJsonAsync("api/journal/create", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task PostJournalAsync(Guid id)
        {
            var response = await _client.PostAsync($"api/journal/post/{id}", null);
            response.EnsureSuccessStatusCode();
        }
    }
}
