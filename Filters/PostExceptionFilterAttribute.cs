using CoinBackend.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CoinBackend.Filters
{
    public class PostExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if(context.Exception is PostUserNotFoundException ex)
            {
                int statusCode = ex.Message.Contains("Email уже зарегистрирован") ? 409 :
                            ex.Message.Contains("Неверный") ? 401 :
                            ex.Message.Contains("можете удалить только свою") ? 403 :
                            ex.Message.Contains("не найден") ? 404 : 400;
            
            context.Result = new ObjectResult(new { error = ex.Message })
            {
                StatusCode = statusCode
            };
                context.ExceptionHandled = true;
            }
        }
    }
}