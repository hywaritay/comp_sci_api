using CompSci.Domain.Dto.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompSci.Domain.Controllers.Crypto;

[ApiExplorerSettings(GroupName = Consts.SwaggerDocName.SecureCrypto.Slug)]
[ApiController]
[Route(Routes.ApiRoute.Secure.App.Crypto.Base)]
public class CryptoController(ILogger<CryptoController> logger) : ControllerBase
{
    [HttpPost]
    [Route(Routes.ApiRoute.Secure.App.Crypto.Encrypt)]
    public async Task<ApiResult> Encrypt(TextRequest data)
    {
        try
        {
            return await Task.FromResult(ApiResponse.Success(CompSciCrypto.Encrypt(data.Value ?? "")));
        }
        catch (Exception e)
        {
            logger.LogError("error");
            return await Task.FromResult(ApiResponse.Error(ErrorHttp.Error, e));
        }
    }
    
    //[Authorize(Roles = Consts.Vars.Roles.BankTransaction)]
    [HttpPost]
    [Route(Routes.ApiRoute.Secure.App.Crypto.Decrypt)]
    public async Task<ApiResult> Decrypt(TextRequest data)
    {
        try
        {
            return await Task.FromResult(ApiResponse.Success(CompSciCrypto.Decrypt(data.Value ?? "")));
        }
        catch (Exception e)
        {
            logger.LogError("error");
            return await Task.FromResult(ApiResponse.Error(ErrorHttp.Error, e));
        }
    }
}