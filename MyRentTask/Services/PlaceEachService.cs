using Microsoft.AspNetCore.Components;
using MyRentTask.Models;

namespace MyRentTask.Services
{
    public class PlaceEachService
    {
        public List<PlaceEachModel> resData;
        public HttpClient _http;

        public PlaceEachService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<PlaceEachModel>> GetPlaceEachData(string id_hash) 
        {
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("guid", "0e8d9575-7a20-4755-9c45-68e695131d8a");
                _http.DefaultRequestHeaders.Add("token", "559a513b-2b93-4575-b1b2-077e2f06379a");

                resData = await _http.GetFromJsonAsync<List<PlaceEachModel>>($"https://apit.my-rent.net/objects/simple_details?id_hash={id_hash}");

                if (resData == null)
                {
                    return new List<PlaceEachModel>();
                }
                return resData;
            }
            catch (Exception es)
            {
                Console.WriteLine("There is an error : " + es);
                return new List<PlaceEachModel>();
            }
        }
    }
}
