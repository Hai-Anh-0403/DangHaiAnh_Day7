
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Day6_DuongVietNam2.Models;
using Day6_DuongVietNam2.Services;
using Microsoft.AspNetCore.Authorization;

public class MovieController : Controller
{
    private readonly Day6_DuongVietNam2Context _context;
    private readonly IGeminiDescriptionService _descriptionService;
    private readonly ILogger<MovieController> _logger;

    public MovieController(
        Day6_DuongVietNam2Context context,
        IGeminiDescriptionService descriptionService,
        ILogger<MovieController> logger)
    {
        _context = context;
        _descriptionService = descriptionService;
        _logger = logger;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateDescription(
        [FromBody] MovieDescriptionRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Vui lòng nhập tên phim và thể loại hợp lệ." });
        }

        var genreName = await _context.Genre
            .Where(genre => genre.Id == request.GenreId)
            .Select(genre => genre.Name)
            .SingleOrDefaultAsync(cancellationToken);
        if (genreName is null)
        {
            return BadRequest(new { message = "Thể loại phim không tồn tại." });
        }

        try
        {
            var releaseYear = request.ReleaseDate?.Year.ToString() ?? "không rõ";
            var description = await _descriptionService.GenerateDescriptionAsync(
                request.Title.Trim(), genreName, releaseYear, cancellationToken);
            return Ok(new { description });
        }
        catch (GeminiConfigurationException exception)
        {
            _logger.LogError(exception, "Gemini description service is not configured.");
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "Chatbot chưa được cấu hình API key trên máy chủ." });
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "Gemini description request failed.");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "Không thể kết nối Gemini. Vui lòng thử lại sau." });
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(exception, "Gemini returned an invalid response.");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "Gemini trả về phản hồi không hợp lệ." });
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogWarning(exception, "Gemini did not return a usable movie description.");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "Gemini chưa tạo được mô tả. Vui lòng thử lại." });
        }
    }

    // GET: MOVIES
    [AllowAnonymous]
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Movie.ToListAsync());
    }
    [Authorize(Roles = "Admin")]
    // GET: MOVIES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }
    [Authorize(Roles = "Admin")]
    // GET: MOVIES/Create
    public IActionResult Create()
    {
        return View();
    }
    [Authorize(Roles = "Admin")]
    // POST: MOVIES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Description,ReleaseDate,Duration,GenreId")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(movie);
    }
    [Authorize(Roles = "Admin")]
    // GET: MOVIES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }
        return View(movie);
    }
    [Authorize(Roles = "Admin")]
    // POST: MOVIES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,Description,ReleaseDate,Duration,GenreId")] Movie movie)
    {
        if (id != movie.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(movie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(movie.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(movie);
    }
    [Authorize(Roles = "Admin")]
    // GET: MOVIES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }
    [Authorize(Roles = "Admin")]
    // POST: MOVIES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var movie = await _context.Movie.FindAsync(id);
        if (movie != null)
        {
            _context.Movie.Remove(movie);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MovieExists(int? id)
    {
        return _context.Movie.Any(e => e.Id == id);
    }
}
