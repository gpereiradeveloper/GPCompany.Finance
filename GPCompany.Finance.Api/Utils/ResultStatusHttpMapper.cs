using GPCompany.Finance.Application.Common.Results;

namespace GPCompany.Finance.Api.Utils
{
    public static class ResultStatusHttpMapper
    {
        public static int ToHttpStatusCode(this ResultStatus status)
        {
            return status switch
            {
                ResultStatus.Success => 200,
                ResultStatus.Created => 201,
                ResultStatus.NoContent => 204,

                ResultStatus.ValidationError => 400,
                ResultStatus.NotFound => 404,
                ResultStatus.Conflict => 409,
                ResultStatus.Unauthorized => 401,
                ResultStatus.Forbidden => 403,

                ResultStatus.BusinessError => 422,
                ResultStatus.ExternalDependencyError => 503,

                _ => 500
            };
        }
    }
}
