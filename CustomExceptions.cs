using System;

namespace MyFirstApi;

public abstract class ApplicationException : Exception
{
    public string ErrorCode { get; } 
    public Dictionary<string, object?> AdditionalData { get; } = new Dictionary<string, object?>();

    protected ApplicationException(string message, string errorCode, Exception? innerException = null) : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}

public class NotFoundException : ApplicationException
{

    public string ResourceName { get; }
    public string ResourceId { get; }

    public NotFoundException(string message, string resourceName, string resourceId, Exception? innerException = null) 
        : base(message, "NOT_FOUND", innerException)
    {
        ResourceName = resourceName;
        ResourceId = resourceId;
        AdditionalData.Add(nameof(ResourceName), resourceName);
        AdditionalData.Add(nameof(ResourceId), resourceId);
     
        
    }
}

public class ForbiddenException : ApplicationException
{

    public string RequiredPermission { get; }
    public string? UserId { get; }
    public ForbiddenException(string message, string requiredPermission, string? userId = null, Exception? innerException = null) 
        : base(message, "FORBIDDEN", innerException)
    {
   
        RequiredPermission = requiredPermission;
        UserId = userId;
        AdditionalData.Add(nameof(RequiredPermission), requiredPermission);
        if (userId != null) AdditionalData.Add(nameof(UserId), userId);

    }
}

public class ConflictException : ApplicationException
{
    public string? ConflictingField { get; }
    public object? ConflictingValue { get; }


    public ConflictException(string message, string? conflictingField = null, string? conflictingValue = null, Exception? innerException = null) 
        : base(message, "CONFLICT", innerException)
    {
        
        ConflictingField = conflictingField;
        ConflictingValue = conflictingValue;
        if (conflictingField != null) AdditionalData.Add(nameof(ConflictingField), conflictingField);
        if (conflictingValue != null) AdditionalData.Add(nameof(ConflictingValue), conflictingValue);
       
    }

  
        
        
        
}


public class ValidationException : ApplicationException
{
   
    private Dictionary <string, List<string>> Errors { get; }
    public ValidationException(string message, string fieldname,string error, Exception? innerException = null) 
        : base(message, "VALIDATION_ERROR", innerException)
    {
        Errors = new Dictionary<string, List<string>>
        {
            { fieldname, new List<string>{ error } }
        };
        
        AdditionalData.Add(nameof(Errors), Errors);
    }

    public ValidationException(string message, Dictionary<string, List<string>> errors, Exception? innerException = null) 
        : base(message, "VALIDATION_ERROR", innerException)
    {
        Errors = errors ?? new Dictionary<string, List<string>>();
        AdditionalData.Add(nameof(Errors), Errors);
    }
}


