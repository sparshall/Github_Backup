using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain.Financial;
using EA.Mulesoft.Models.Domain.FinancialGrants;
using EA.Mulesoft.Providers;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class FinancialController : ControllerBase
    {
        private readonly IFinancialProvider _financialProvider;
        private readonly IntDbContext _sampleContext;

        private readonly string _correlationId = Guid.NewGuid().ToString();
        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public FinancialController(IFinancialProvider financialProvider, IntDbContext sampleContext)
        {
            _financialProvider = financialProvider;
            _financialProvider.SetCorrelationId(_correlationId);
            _sampleContext = sampleContext;
        }

        [HttpPost("gifts")]
        public async Task<IActionResult> GetGifts([FromBody] GiftsRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetGifts(options) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _financialProvider.GetGiftsAsync(options, _sampleContext);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpGet("isdoutbound")]
        public async Task<IActionResult> GetIsdOutbound(/*[FromBody] IsdOutboundRequestOptions options*/)
        {
            var options = new IsdOutboundRequestOptions();
            //options.DocumentStatus = "APPROVED";
            options.Count = 100;
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetIsdOutbound(options) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");
            var list = new List<string>{ "SD00013001", "SD00013002", "SD00013003", "SD00013004", "SD00013005", "SD00013006", "SD00013007", "SD00013008", "SD00013009", "SD00013010", "SD00013011", "SD00013012", "SD00013013", "SD00013014", "SD00013015", "SD00013016", "SD00013017", "SD00013018", "SD00013019", "SD00013020", "SD00013021", "SD00013022", "SD00013023", "SD00013024", "SD00013025", "SD00013026", "SD00013027", "SD00013028", "SD00013029", "SD00013030", "SD00013031", "SD00013032", "SD00013033", "SD00013034", "SD00013035", "SD00013036", "SD00013037", "SD00013038", "SD00013039", "SD00013040", "SD00022630", "SD00022631", "SD00022632", "SD00022633", "SD00022634", "SD00022635", "SD00022636", "SD00022637", "SD00022638", "SD00022639", "SD00022708", "SD00022709", "SD00022710", "SD00022711", "SD00022712", "SD00022713", "SD00022714", "SD00022715", "SD00022716", "SD00022717", "SD00022718", "SD00022719", "SD00022720", "SD00022721", "SD00022722", "SD00022723", "SD00022724", "SD00022725", "SD00022726", "SD00022727", "SD00022728", "SD00022729", "SD00022730", "SD00022731", "SD00022732", "SD00022733", "SD00022734", "SD00022735", "SD00022736", "SD00022737", "SD00022738", "SD00022739", "SD00022740", "SD00022741", "SD00022742", "SD00022743", "SD00022744", "SD00022745", "SD00022746", "SD00022747", "SD00022748", "SD00022749", "SD00022750", "SD00022751", "SD00022752", "SD00022753", "SD00022754", "SD00022755", "SD00022756", "SD00022757", "SD00022758", "SD00022759", "SD00022760", "SD00022761", "SD00022762", "SD00022763", "SD00022764", "SD00022765", "SD00022766", "SD00022767", "SD00022768", "SD00022769", "SD00022770", "SD00022771", "SD00025386", "SD00025387", "SD00025388", "SD00025389", "SD00025390", "SD00025391", "SD00025392", "SD00025393", "SD00025394", "SD00025395", "SD00025396", "SD00025397", "SD00025459", "SD00025460", "SD00025461", "SD00025462", "SD00025463", "SD00025464", "SD00025465", "SD00025466", "SD00025467", "SD00025468", "SD00025469", "SD00025470", "SD00025471", "SD00025472", "SD00025473", "SD00025474", "SD00025475", "SD00025477", "SD00025478", "SD00025479", "SD00025480", "SD00025481", "SD00025482", "SD00025483", "SD00025484", "SD00025485", "SD00025486", "SD00025487", "SD00025488", "SD00025489", "SD00025490", "SD00025491", "SD00025492", "SD00025493", "SD00025494", "SD00025502", "SD00025503", "SD00025504", "SD00025505", "SD00025506", "SD00025507", "SD00025508", "SD00025509", "SD00025510", "SD00025511", "SD00025512", "SD00025513", "SD00025514", "SD00025515", "SD00025516", "SD00025517", "SD00025518", "SD00025519", "SD00025520", "SD00025521", "SD00025522", "SD00025523", "SD00025524", "SD00025525", "SD00025526", "SD00025527", "SD00025528", "SD00025529", "SD00025530", "SD00025531", "SD00025532", "SD00025533", "SD00025534", "SD00025535", "SD00025536", "SD00025537", "SD00025538", "SD00025539", "SD00025540", "SD00025541", "SD00025542", "SD00025543", "SD00025544", "SD00025545", "SD00025546", "SD00025547", "SD00025548", "SD00025549", "SD00025550", "SD00025551", "SD00025552", "SD00025553", "SD00025554", "SD00025555", "SD00025556", "SD00025557", "SD00025558", "SD00025559", "SD00025560", "SD00025561", "SD00025562", "SD00025563", "SD00025564", "SD00025565", "SD00025566", "SD00025567", "SD00025568", "SD00025569", "SD00025570", "SD00025571", "SD00025572", "SD00025573", "SD00025574", "SD00025575", "SD00025576", "SD00025577", "SD00025578", "SD00025579", "SD00025580", "SD00025581", "SD00025582", "SD00025583", "SD00025584", "SD00025585", "SD00025586", "SD00025587", "SD00025588", "SD00025589", "SD00025590", "SD00025591", "SD00025592", "SD00025593", "SD00025594", "SD00025595", "SD00025596", "SD00025597", "SD00025598", "SD00025599", "SD00025600", "SD00025601", "SD00025602", "SD00025603", "SD00025604", "SD00025605", "SD00025606", "SD00025607", "SD00025608", "SD00025609", "SD00025610", "SD00025611", "SD00025612", "SD00025613", "SD00025614", "SD00025615", "SD00025616", "SD00025617", "SD00025618", "SD00025619", "SD00025620", "SD00025621", "SD00025622", "SD00025623", "SD00025624", "SD00025625", "SD00025627", "SD00025628", "SD00025629", "SD00025630", "SD00025631", "SD00025632", "SD00025633", "SD00025634", "SD00025635", "SD00025901", "SD00025902", "SD00025903", "SD00025904", "SD00025905", "SD00025906", "SD00025907", "SD00025908", "SD00025909", "SD00025910", "SD00025911", "SD00025912", "SD00025913", "SD00025914", "SD00025915", "SD00025916", "SD00025917", "SD00025918", "SD00025919", "SD00025920", "SD00025921", "SD00025922", "SD00025923", "SD00025924", "SD00025925", "SD00025926", "SD00025927", "SD00025928", "SD00025929", "SD00025930", "SD00025931", "SD00025932", "SD00025933", "SD00025934", "SD00025935", "SD00025936", "SD00025937", "SD00025938", "SD00025939", "SD00025940", "SD00025941", "SD00025942", "SD00025943", "SD00025944", "SD00025945", "SD00025946", "SD00025947", "SD00025948", "SD00025949", "SD00025950", "SD00025951", "SD00025952", "SD00025953", "SD00025954", "SD00025955", "SD00025956", "SD00025957", "SD00025958", "SD00025959", "SD00025960", "SD00025961", "SD00025962", "SD00025963", "SD00025964", "SD00025965", "SD00025966", "SD00025967", "SD00025968", "SD00025969", "SD00025970", "SD00025971", "SD00025972", "SD00025973", "SD00025974", "SD00025975", "SD00025976", "SD00025977", "SD00025978", "SD00025979", "SD00025980", "SD00025981", "SD00025982", "SD00025983", "SD00025984", "SD00025985", "SD00025986", "SD00025987", "SD00025988", "SD00025989", "SD00025990", "SD00025991", "SD00025992", "SD00025993", "SD00025994", "SD00025995", "SD00025996", "SD00025997", "SD00025998", "SD00025999", "SD00026000", "SD00026001", "SD00026002", "SD00026003", "SD00026004", "SD00026005", "SD00026006", "SD00026007", "SD00026008", "SD00026009", "SD00026010", "SD00026011", "SD00026012", "SD00026013", "SD00026014", "SD00026015", "SD00026016", "SD00026017", "SD00026018", "SD00026019", "SD00026020", "SD00026021", "SD00026022", "SD00026023", "SD00026024", "SD00026025", "SD00026026", "SD00026027", "SD00026028", "SD00026029", "SD00026030", "SD00026031", "SD00026032", "SD00026033", "SD00026034", "SD00026035", "SD00026036", "SD00026037", "SD00026038", "SD00026039", "SD00026040", "SD00026041", "SD00026042", "SD00026043", "SD00026044", "SD00026065", "SD00026066", "SD00026067", "SD00026068", "SD00026069", "SD00026070", "SD00026071", "SD00026072", "SD00026073", "SD00026074", "SD00026075", "SD00026076", "SD00026077", "SD00026078", "SD00026079", "SD00026080", "SD00026081", "SD00026082", "SD00026083", "SD00026084", "SD00026085", "SD00026086", "SD00026087", "SD00026088", "SD00026089", "SD00026090", "SD00026091", "SD00026092", "SD00026093", "SD00026094", "SD00026095", "SD00026096", "SD00026098", "SD00026099", "SD00026100", "SD00026101", "SD00026102", "SD00026103", "SD00026104", "SD00026105", "SD00026106", "SD00026107", "SD00026108", "SD00026109", "SD00026110", "SD00026111", "SD00026112", "SD00026113", "SD00026114", "SD00026115", "SD00026116", "SD00026117", "SD00026118", "SD00026119", "SD00026120", "SD00026121", "SD00026122", "SD00026123", "SD00026124", "SD00026125", "SD00026126", "SD00026127", "SD00026128", "SD00026129", "SD00026130", "SD00026131", "SD00026132", "SD00026133", "SD00026134", "SD00026135", "SD00026136", "SD00026137", "SD00026138", "SD00026139", "SD00026140", "SD00026141", "SD00026142", "SD00026143", "SD00026144", "SD00026145", "SD00026146", "SD00026147", "SD00026148", "SD00026149", "SD00026150", "SD00026151", "SD00026152", "SD00026153", "SD00026154", "SD00026155", "SD00026156", "SD00026157", "SD00026158", "SD00026159", "SD00026160", "SD00026161", "SD00026162", "SD00026163", "SD00026164", "SD00026165", "SD00026166", "SD00026167", "SD00026168", "SD00026169", "SD00026170", "SD00026171", "SD00026172", "SD00026173", "SD00026174", "SD00026175", "SD00026176", "SD00026177", "SD00026178", "SD00026179", "SD00026180", "SD00026181", "SD00026182", "SD00026183", "SD00026184", "SD00026185", "SD00026186", "SD00026187", "SD00026188", "SD00026189", "SD00026190", "SD00026191", "SD00026192", "SD00026193", "SD00026194", "SD00026195", "SD00026196", "SD00026197", "SD00026198", "SD00026199", "SD00026200", "SD00026201", "SD00026202", "SD00026203", "SD00026204", "SD00026205", "SD00026206", "SD00026212", "SD00026213", "SD00026214", "SD00026215", "SD00026216", "SD00026217", "SD00026218", "SD00026219", "SD00026220", "SD00026221", "SD00026222", "SD00026223", "SD00026224", "SD00026225", "SD00026226", "SD00026227", "SD00026229", "SD00026230", "SD00026231", "SD00026232", "SD00026233", "SD00026234", "SD00026235", "SD00026236", "SD00026237", "SD00026238", "SD00026239", "SD00026240", "SD00026241", "SD00026242", "SD00026243", "SD00026244", "SD00026245", "SD00026246", "SD00026247", "SD00026248", "SD00026249", "SD00026250", "SD00026251", "SD00026252", "SD00026253", "SD00026254", "SD00026255", "SD00026256", "SD00026257", "SD00026258", "SD00026259", "SD00026260", "SD00026261", "SD00026262", "SD00026263", "SD00026264", "SD00026265", "SD00026266", "SD00026267", "SD00026268", "SD00026269", "SD00026270", "SD00026271", "SD00026272", "SD00026274", "SD00026275", "SD00026276", "SD00026277", "SD00026278", "SD00026279", "SD00026280", "SD00026281", "SD00026282", "SD00026283", "SD00026284", "SD00026285", "SD00026286", "SD00026287", "SD00026288", "SD00026289", "SD00026290", "SD00026291", "SD00026292", "SD00026293", "SD00026294", "SD00026295", "SD00026296", "SD00026297", "SD00026298", "SD00026299", "SD00026300", "SD00026301", "SD00026302", "SD00026303", "SD00026304", "SD00026305", "SD00026306", "SD00026307", "SD00026308", "SD00026309", "SD00026310", "SD00026311", "SD00026312", "SD00026313", "SD00026314", "SD00026315", "SD00026316", "SD00026317", "SD00026318", "SD00026319", "SD00026320", "SD00026321", "SD00026322", "SD00026323", "SD00026324", "SD00026325", "SD00026326", "SD00026394", "SD00033690", "SD00033691", "SD00033692", "SD00033693", "SD00033694", "SD00033695", "SD00033696", "SD00033697", "SD00033698", "SD00033699", "SD00033700", "SD00033701", "SD00033702", "SD00033703", "SD00033704", "SD00033705", "SD00033706", "SD00033707", "SD00033708", "SD00033709", "SD00033710", "SD00033711", "SD00033712", "SD00033713", "SD00033714", "SD00033715", "SD00033716", "SD00033717", "SD00033718", "SD00033719", "SD00033720", "SD00033721", "SD00033722", "SD00033723", "SD00033724", "SD00033725", "SD00033726", "SD00033727", "SD00033728", "SD00033729", "SD00033730", "SD00033731", "SD00033732", "SD00033733", "SD00033734", "SD00033735", "SD00033736", "SD00033737", "SD00033738", "SD00033739", "SD00033740", "SD00033741", "SD00033742", "SD00033743", "SD00033744", "SD00033745", "SD00033746", "SD00033747", "SD00033748", "SD00033749", "SD00033750", "SD00033751", "SD00033752", "SD00033753", "SD00033754", "SD00033755", "SD00033756", "SD00033757", "SD00033758", "SD00033759", "SD00033760", "SD00033761", "SD00033762", "SD00033763", "SD00033764", "SD00033765", "SD00033766", "SD00033767", "SD00033768" };
            var count = 0;
            var defaultAmount = 100;
            var max = list.Count % defaultAmount == 0 ? list.Count / defaultAmount : list.Count / defaultAmount + 1;
            int results = 0;
            for (int n=0;n<max;n++)
            {
                var z = list.Skip(n * defaultAmount).Take(defaultAmount);
                options.IsdId = string.Join(',', z);
                var result = _financialProvider.GetIsdOutboundAsync(options, _sampleContext,null,n==0?true:false).GetAwaiter().GetResult();
                results += result;
            }

            _resultsBuilder.AppendLine($"Total records processed: {results}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpGet("isps")]
        public async Task<IActionResult> GetISP(/*[FromBody] ISPRequestOptions options*/) 
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetIsdOutbound(options) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var options = new ISPRequestOptions();
            //options.ISPId = "ISP0000001,ISP0000002";

            var result = await _financialProvider.GetISPsAsync(options, _sampleContext);

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpPost("journals")]
        public async Task<IActionResult> GetJournals([FromBody] JournalRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetJournals(options) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _financialProvider.GetJournalsAsync(options, _sampleContext);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpPost("isdinbound")]
        public async Task<IActionResult> PostIsdInbound([FromBody] InternalServiceDeliveryInbound body)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetIsdOutbound(options) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            if (body?.InternalServiceDeliveryLines == null)
            {
                var sampleBody = System.IO.File.ReadAllText($"Data\\IsdInboundRequest.json");
                body = JsonConvert.DeserializeObject<InternalServiceDeliveryInbound>(sampleBody);
            }

            try
            {
                var result = await _financialProvider.PostIsdInboundAsync(body);

                _resultsBuilder.AppendLine($"Total records processed: {result.Data.Count()}.");

                var endTime = DateTime.Now;
                _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

                return Ok(_resultsBuilder.ToString());
            }
            catch (Exception ex)
            {
                var errorBuilder = new StringBuilder();
                errorBuilder.AppendLine(ex.Message);
                foreach (var dataValue in ex.Data.Values)
                {
                    errorBuilder.AppendLine(dataValue.ToString());
                }

                return StatusCode((int)HttpStatusCode.BadRequest, errorBuilder.ToString());
            }
        }

        [HttpPost("grants")]
        public async Task<IActionResult> GetGrants([FromBody] GrantRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetJournals(options) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _financialProvider.GetGrantsAsync(options, _sampleContext);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var count = GetSomeGrants();

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpPost("projects")]
        public async Task<IActionResult> GetProjects([FromBody] ProjectRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetJournals(options) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _financialProvider.GetProjectsAsync(options, _sampleContext);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var count = GetSomeProjects();

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        private int GetSomeGrants()
        {
            var grants = _sampleContext.Grants
                .Take(100)
                .Include(g => g.WorkTags)
                .ThenInclude(wt => wt.AllowedList)
                .Include(g => g.WorkTags)
                .ThenInclude(wt => wt.Default)
                .ToList();
            return grants.Count;
        }

        private int GetSomeProjects()
        {
            var projects = _sampleContext.Projects
                .Take(100)
                .Include(p => p.ProjectOwner)
                .Include(p => p.ProjectGroups)
                .Include(p => p.BalancingWorktag)
                .Include(p => p.OptionalBalancingWorktags)
                .Include(p => p.WorkTags)
                .ThenInclude(wt => wt.Default)
                .Include(p => p.WorkTags)
                .ThenInclude(wt => wt.AllowedList)                
                .Include(p => p.WorkTags)
                .ThenInclude(wt => wt.WorktagType)
                .ToList();
            return projects.Count;
        }


    }
}
