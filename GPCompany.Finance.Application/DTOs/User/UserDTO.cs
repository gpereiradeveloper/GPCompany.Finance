using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace GPCompany.Finance.Application.DTOs.User
{
    public class UserDTO
    {
        [JsonIgnore, JsonPropertyName("id")]
        public Guid? Id { get; set; }

        [JsonPropertyName("user_name")]
        public required string UserName { get; set; }

        [JsonPropertyName("email")]
        public required string Email { get; set; }

        [JsonPropertyName("last_login")]
        public DateTime? LastLogin { get; set; }
    }
}
