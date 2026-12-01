using System;
using System.Collections.Generic;

namespace ERP.Application.Common;
public sealed class OperationResult
{
    public bool IsSuccess { get; }
    public List<string> Errors { get; }

    private OperationResult(bool isSuccess, List<string>? errors = null)
    {
        IsSuccess = isSuccess;
        Errors = errors ?? new List<string>();
    }

    // Nueva sintaxis: '=>' equivale a 'return'
    //public static OperationResult Success() => new(true);
    //public static OperationResult Failure(List<string> errors) => new(false, errors);
    //public static OperationResult Failure(string error) => new(false, new List<string> { error });

    public static OperationResult Success() 
    {
        return new(true); 
    }
    public static OperationResult Failure(List<string> errors) 
    { 
        return new(false, errors); 
    }
    public static OperationResult Failure(string error)
    {
        return new(false, new List<string> { error });
    }
}