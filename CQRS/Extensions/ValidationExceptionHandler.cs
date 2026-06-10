using Microsoft.AspNetCore.Diagnostics;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

public class ValidationExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // 1. نتأكد إن الخطأ من نوع Validation
        if (exception is not ValidationException validationException)
        {
            return false; // بنقول للـ Pipeline: ده مش تخصصي، خلي حد تاني يعالجه
        }

        // 2. تجميع الأخطاء بشكل احترافي
        var errors = validationException.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        // 3. استخدام ProblemDetails (المعيار العالمي الحديث لردود الـ APIs)
        var problemDetails = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation Error",
            Detail = "One or more validation errors occurred."
        };

        // 4. إرسال الرد
        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true; // بنقول للـ Pipeline: تمت معالجة الخطأ بنجاح، متكملش
    }
}