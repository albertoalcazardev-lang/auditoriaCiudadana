using VyTSystems.Application.Common.Results;

namespace VyTSystems.API.Extensions;

internal static class ApiResultExtensions
{
    public static Result PropagateFailure(this Result failed) =>
        failed.Error.Type == ErrorType.Validation
            ? Result.ValidationFailure(failed.ValidationErrors)
            : Result.Failure(failed.Error);

    public static Result<TTarget> PropagateFailure<TTarget>(this Result failed) =>
        failed.Error.Type == ErrorType.Validation
            ? Result.ValidationFailure<TTarget>(failed.ValidationErrors)
            : Result.Failure<TTarget>(failed.Error);

    public static Result<TTarget> MapTo<TSource, TTarget>(
        this Result<TSource> source,
        Func<TSource, TTarget> map) =>
        source.IsSuccess
            ? Result.Success(map(source.Value))
            : source.PropagateFailure<TTarget>();
}
