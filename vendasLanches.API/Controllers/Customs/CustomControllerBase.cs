using Microsoft.AspNetCore.Mvc;
using vendasLanches.Application.Commands;

namespace vendasLanches.API.Controllers.Customs
{
    public abstract class CustomControllerBase : Controller
    {
        protected ActionResult CustomResponse(CommandResult result, string viewName = null!, object model = null!)
        {
            if (!result.Success)
            {
                // Retorna uma View de erro (ex: Error.cshtml)
                return View("Error", result);
            }

            if (result.Success && viewName != null)
            {
                // Renderiza a View informada com o modelo
                return View(viewName, model ?? result);
            }

            // Caso padrão: retorna uma View genérica de sucesso
            return View("Success", result);
        }
    }
}