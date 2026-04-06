using System;
using System.Web.Http;
using DotNetCapicomWebSample.Web.Models;
using DotNetCapicomWebSample.Web.Services;

namespace DotNetCapicomWebSample.Web.Controllers
{
    [RoutePrefix("api/crypto")]
    public sealed class CryptoController : ApiController
    {
        [HttpGet]
        [Route("status")]
        public IHttpActionResult Status()
        {
            return Ok(new StatusResponse
            {
                Available = CapicomCryptography.IsAvailable()
            });
        }

        [HttpPost]
        [Route("encrypt")]
        public IHttpActionResult Encrypt(CryptoRequest request)
        {
            return Process(request, CapicomCryptography.Encrypt);
        }

        [HttpPost]
        [Route("decrypt")]
        public IHttpActionResult Decrypt(CryptoRequest request)
        {
            return Process(request, CapicomCryptography.Decrypt);
        }

        private IHttpActionResult Process(CryptoRequest request, Func<string, string, string> operation)
        {
            if (request == null)
            {
                return BadRequestResponse("リクエストが空です。");
            }

            if (!CapicomCryptography.IsAvailable())
            {
                return InternalServerErrorResponse("CAPICOM が利用できません。");
            }

            try
            {
                string result = operation(request.Text ?? string.Empty, request.Key ?? string.Empty);
                return Ok(new CryptoResponse
                {
                    Success = true,
                    Result = result,
                    Error = null
                });
            }
            catch (ArgumentException ex)
            {
                return Content(System.Net.HttpStatusCode.BadRequest, new CryptoResponse
                {
                    Success = false,
                    Result = null,
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return Content(System.Net.HttpStatusCode.InternalServerError, new CryptoResponse
                {
                    Success = false,
                    Result = null,
                    Error = ex.Message
                });
            }
        }

        private IHttpActionResult BadRequestResponse(string message)
        {
            return Content(System.Net.HttpStatusCode.BadRequest, new CryptoResponse
            {
                Success = false,
                Result = null,
                Error = message
            });
        }

        private IHttpActionResult InternalServerErrorResponse(string message)
        {
            return Content(System.Net.HttpStatusCode.InternalServerError, new CryptoResponse
            {
                Success = false,
                Result = null,
                Error = message
            });
        }
    }
}
