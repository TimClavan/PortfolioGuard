using PortfolioGuard.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace PortfolioGuard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PortfoliosController : ControllerBase
{
    private static readonly List<Portfolio> Portfolios = new();

    [HttpGet]
    public ActionResult<IEnumerable<Portfolio>> GetAll()
    {
        return Ok(Portfolios);
    }

    [HttpGet("{id}")]
    public ActionResult<Portfolio> GetById(string id)
    {
        var portfolio = Portfolios.FirstOrDefault(p => p.Id == id);
        if (portfolio == null)
            return NotFound();
        return Ok(portfolio);
    }

    [HttpPost]
    public ActionResult<Portfolio> Create([FromBody] Portfolio portfolio)
    {
        Portfolios.Add(portfolio);
        return CreatedAtAction(nameof(GetById), new { id = portfolio.Id }, portfolio);
    }

    [HttpPut("{id}")]
    public ActionResult<Portfolio> Update(string id, [FromBody] Portfolio portfolio)
    {
        var existing = Portfolios.FirstOrDefault(p => p.Id == id);
        if (existing == null)
            return NotFound();

        existing.Name = portfolio.Name;
        existing.Positions = portfolio.Positions;
        existing.LastModified = DateTime.UtcNow;

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(string id)
    {
        var portfolio = Portfolios.FirstOrDefault(p => p.Id == id);
        if (portfolio == null)
            return NotFound();

        Portfolios.Remove(portfolio);
        return NoContent();
    }
}
