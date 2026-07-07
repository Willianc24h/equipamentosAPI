using System.Net;
using System.Text.Json;

namespace EquipamentosApi.Middleware {
	public class ErrorHandlingMiddleware {
		private readonly RequestDelegate _next;

		public ErrorHandlingMiddleware(RequestDelegate next) {
			_next = next;
		}

		public async Task InvokeAsync(HttpContext context) {
			try {
				await _next(context);
			} catch (Exception ex) {
				await HandleExceptionAsync(context, ex);
			}
		}

		private static Task HandleExceptionAsync(HttpContext context, Exception exception) {
			context.Response.ContentType = "application/json";

			var response = new {
				Message = exception.Message,
				StatusCode = (int)HttpStatusCode.InternalServerError
			};

			var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
			var json = JsonSerializer.Serialize(response, options);

			return context.Response.WriteAsync(json);
		}
	}
}