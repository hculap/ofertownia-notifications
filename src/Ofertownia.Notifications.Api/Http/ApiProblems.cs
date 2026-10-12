namespace Ofertownia.Notifications.Api.Http;

public static class ApiProblems
{
    public static IResult Validation(ValidationErrors errors) =>
        TypedResults.ValidationProblem(errors.ToDictionary(), title: "Nieprawidłowe dane");
}
