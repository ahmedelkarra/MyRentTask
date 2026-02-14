using MyRentTask.Models;
using static MyRentTask.Components.Pages.Home;

namespace MyRentTask.Services
{
    public class DataService
    {
        public List<DataModel> resData;
        private readonly HttpClient _http;

        public DataService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<DataModel>> GetDataAsync()
        {
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("guid", "0e8d9575-7a20-4755-9c45-68e695131d8a");
                _http.DefaultRequestHeaders.Add("token", "559a513b-2b93-4575-b1b2-077e2f06379a");

                resData = await _http.GetFromJsonAsync<List<DataModel>>("https://apit.my-rent.net/objects/simple_list");

                if (resData == null)
                {
                    return new List<DataModel>();
                }
                return resData;
            }
            catch (Exception es)
            {
                Console.WriteLine("There is an error : " + es);
                return new List<DataModel>();
            }
        }
    }
}
