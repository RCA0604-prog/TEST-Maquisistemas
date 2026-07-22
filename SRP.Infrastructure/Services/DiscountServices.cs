using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using SRP.Application.Interfaces;
using SRP.Infrastructure.Dto;

namespace SRP.Infrastructure.Services
{
    public class DiscountServices : IDiscountServices
    {
        private readonly HttpClient _httpClient;

        public DiscountServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<int> GetDiscountAsync(int productId)
        {
            try
            {
                var response = await _httpClient.GetAsync("discounts");

                if (!response.IsSuccessStatusCode)
                {
                    return 0;
                }

                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var discounts = System.Text.Json.JsonSerializer.Deserialize<List<MockDiscountDto>>(json, options);

                var discountSearched = discounts.FirstOrDefault(x => x.ProductId == productId.ToString());

                if (discountSearched != null)
                    return discountSearched.DiscountPercentage;
                else
                    return 0;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
    }
}