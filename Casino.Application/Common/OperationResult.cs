using System;
using System.Collections.Generic;
using System.Text;

namespace Casino.Application.Common;

public record OperationResult(bool Succeeded, string? Error = null)
{
    public static OperationResult Success() => new(true);
    public static OperationResult Failure(string error) => new(false, error);
}

public record OperationResult<T>(bool Succeeded, T? Data = default, string? Error = null)
{
    public static OperationResult<T> Success(T data) => new(true, data);
    public static OperationResult<T> Failure(string error) => new(false, default, error);
}