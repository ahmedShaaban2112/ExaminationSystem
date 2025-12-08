using ExaminationSystem.Dtos;
using ExaminationSystem.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ExamsController : ControllerBase
    {
        private readonly ExamRepository _repository;
        private readonly IMemoryCache _memoryCache;
        private readonly IDistributedCache _distributedCache;

        public ExamsController(ExamRepository repository , IMemoryCache memoryCache , IDistributedCache distributedCache)
        {
            _repository = repository;
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
        }

        [HttpPost]
        public async Task<bool> Create(CreateExamDto dto)
        {
            return true;
        }

        [HttpPost]
        public bool TestSetDataInMemory()
        {
            //_memoryCache.Set("key1", message);
            var obj = new
            {
                Name = "Ahmed",
                Age = 27
            };

            var data = Newtonsoft.Json.JsonConvert.SerializeObject(obj);

            _distributedCache.SetString("key_2", data, new DistributedCacheEntryOptions
            {
                AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(30)
            });

            return true;
        }

        [HttpGet]
        public ActionResult TestGetDataFromMemory()
        {
            string data = string.Empty;
            //   _memoryCache.TryGetValue("key1", out data); 
            data =  _distributedCache.GetString("key_2");
            var obj = JsonConvert.DeserializeObject<Person>(data);
            return Ok(obj);
        }
    }
}

public class Person
{
    public string Name { get; set; }
    public string Age { get; set; }
}
