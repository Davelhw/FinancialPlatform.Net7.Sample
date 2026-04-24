using AutoMapper;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using FinancialPlatform.Web.Configurations;
using FinancialPlatform.Web.Dtos;
using FinancialPlatform.Web.Models;
using FinancialPlatform.Web.Services;
using static Org.BouncyCastle.Math.EC.ECCurve;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FinancialPlatform.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MerchantUserTopUpController : ControllerBase
    {

        private readonly ITopUpService _topUpService;
        private readonly ILogger<MerchantUserTopUpController> _logger;
        private readonly IMapper _mapper;

        public MerchantUserTopUpController(ITopUpService topUpService, 
            ILogger<MerchantUserTopUpController> logger,
            IMapper mapper)
        {
            _topUpService = topUpService;
            _logger = logger;
            _mapper = mapper;
        }

        //// GET: api/<MerchantUserTopUpController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        // GET api/<MerchantUserTopUpController>/5
        [HttpGet]
        public async Task<IActionResult> Get(MerchantRefDto merchantRef)
        {
            //return _mapper.Map<Student>(studentDTO);
            List<MerchantApiConfigModel> merchantApiConfig = _topUpService.QueryMerchantApiConfigModel_ApiKeyApiSecret(merchantRef.ApiKey, merchantRef.ApiSecret);

            if (merchantApiConfig.Count == 1)
            {
                List<MerchantTopUpRequestDataModel> req = await _topUpService.QueryMerchantTopUpRequest_MerchantCodeRefId(merchantRef.MerchantCode, merchantRef.MerchantRefId);
                List<MerchantTopUpDetailsDto> result = _mapper.Map<List<MerchantTopUpDetailsDto>>(req);

                if (req == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(result[0]);
                }

            }
            else
            {
                return BadRequest();
            }
        }

        // POST api/<MerchantUserTopUpController>
        [HttpPost]
        public async Task<IActionResult> Post(MerchantTopUpRequestModel merchantTopUpRequest)
        {
            string baseUrl = $"{Request.Scheme}://{Request.Host.Value}/";

            var response = await _topUpService.MerchantTopUpRequest(merchantTopUpRequest, baseUrl);
            return Ok(response);
        }

        // PUT api/<MerchantUserTopUpController>/5

        // DELETE api/<MerchantUserTopUpController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
