using Microsoft.AspNetCore.Mvc;
using PublicSurvey.Application.DTOs;
using PublicSurvey.Web.Services;

namespace PublicSurvey.Web.Controllers;

public class SurveysController : Controller
{
    private readonly ISurveyApiService _surveyApiService;
    private readonly ILogger<SurveysController> _logger;

    public SurveysController(ISurveyApiService surveyApiService, ILogger<SurveysController> logger)
    {
        _surveyApiService = surveyApiService;
        _logger = logger;
    }

    public IActionResult Index()
    {
        // Por enquanto, apenas redireciona para criar pesquisa
        // Em uma versão futura, poderia listar pesquisas existentes
        return RedirectToAction(nameof(Create));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateSurveyRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSurveyRequest request)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var response = await _surveyApiService.CreateSurveyAsync(request);

        if (response == null)
        {
            ModelState.AddModelError("", "Erro ao criar pesquisa. Tente novamente.");
            return View(request);
        }

        TempData["SuccessMessage"] = $"Pesquisa criada com sucesso! ID: {response.Id}";
        return RedirectToAction(nameof(Details), new { id = response.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var survey = await _surveyApiService.GetSurveyAsync(id);

        if (survey == null)
        {
            return NotFound();
        }

        return View(survey);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitAnswers(int id, SubmitAnswersRequest request)
    {
        if (!ModelState.IsValid)
        {
            var survey = await _surveyApiService.GetSurveyAsync(id);
            if (survey == null)
            {
                return NotFound();
            }
            return View("Details", survey);
        }

        var success = await _surveyApiService.SubmitAnswersAsync(id, request);

        if (!success)
        {
            ModelState.AddModelError("", "Erro ao submeter respostas. Tente novamente.");
            var survey = await _surveyApiService.GetSurveyAsync(id);
            if (survey == null)
            {
                return NotFound();
            }
            return View("Details", survey);
        }

        TempData["SuccessMessage"] = "Respostas submetidas com sucesso!";
        return RedirectToAction(nameof(Summary), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Summary(int id)
    {
        var summary = await _surveyApiService.GetSurveySummaryAsync(id);

        if (summary == null)
        {
            return NotFound();
        }

        return View(summary);
    }
}

