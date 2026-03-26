using System.Diagnostics;
using System.Globalization;
using Demo.Models;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Demo.Controllers;

public class HomeController : Controller
{
    private readonly IStringLocalizer<SharedResource> _localizer;
    private static readonly DateTime DemoDate = new(2026, 3, 24);

    public HomeController(IStringLocalizer<SharedResource> localizer)
    {
        _localizer = localizer;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = _localizer["HomeTitle"];
        return View();
    }

    [HttpGet]
    public IActionResult GetTranslations()
    {
        var culture = CultureInfo.CurrentCulture;
        var formattedDate = GetFormattedDate(culture);
        var formattedPrice = GetFormattedPrice(culture);

        return Json(new Dictionary<string, string>
        {
            ["CurrentCulture"] = culture.Name,
            ["AppName"] = _localizer["AppName"],
            ["HomeTitle"] = _localizer["HomeTitle"],
            ["NavHome"] = _localizer["NavHome"],
            ["NavPrivacy"] = _localizer["NavPrivacy"],
            ["ArticleTitle"] = _localizer["ArticleTitle"],
            ["ArticleDateLabel"] = _localizer["ArticleDateLabel"],
            ["ArticleDateValue"] = formattedDate,
            ["PriceLabel"] = _localizer["PriceLabel"],
            ["PriceValue"] = formattedPrice,
            ["Language"] = _localizer["Language"],
            ["Vietnamese"] = _localizer["Vietnamese"],
            ["English"] = _localizer["English"],
            ["Chinese"] = _localizer["Chinese"],
            ["Korean"] = _localizer["Korean"],
            ["Japanese"] = _localizer["Japanese"],
            ["ChangeLanguage"] = _localizer["ChangeLanguage"],
            ["PasswordPlaceholder"] = _localizer["PasswordPlaceholder"],
            ["LoginButton"] = _localizer["LoginButton"],
            ["LoginSuccessful"] = _localizer["LoginSuccessful"],
            ["InvalidPassword"] = _localizer["InvalidPassword"],
            ["PrivacyTitle"] = _localizer["PrivacyTitle"],
            ["PrivacyDescription"] = _localizer["PrivacyDescription"]
        });
    }

    [HttpPost]
    public IActionResult SetCulture(string culture)
    {
        var requestCulture = new RequestCulture(culture);
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(requestCulture),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = false,
                IsEssential = true,
                SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax
            }
        );

        return Json(new { success = true, culture });
    }

    [HttpPost]
    public IActionResult Login(string password)
    {
        var message = password == "123"
            ? _localizer["LoginSuccessful"].ToString()
            : _localizer["InvalidPassword"].ToString();

        return Json(new { message });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static string GetFormattedDate(CultureInfo culture) =>
        culture.Name switch
        {
            "vi-VN" => DemoDate.ToString("dd/MM/yyyy", culture),
            "zh-CN" => DemoDate.ToString("yyyy年M月d日", culture),
            "ko-KR" => DemoDate.ToString("yyyy년 M월 d일", culture),
            "ja-JP" => DemoDate.ToString("yyyy年M月d日", culture),
            _ => DemoDate.ToString("MMMM d, yyyy", culture)
        };

    private static string GetFormattedPrice(CultureInfo culture) =>
        culture.Name switch
        {
            "vi-VN" => string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} \u20AB", 500000m),
            "zh-CN" => 45m.ToString("C", culture),
            "ko-KR" => 28000m.ToString("C0", culture),
            "ja-JP" => 3000m.ToString("C0", culture),
            _ => 20m.ToString("C", culture)
        };
}
