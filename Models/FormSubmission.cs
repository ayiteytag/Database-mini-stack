using System;
using System.ComponentModel.DataAnnotations;

namespace Database_mini_stack.Models
{
    public class FormSubmission
    {
        public int id { get; set;}

        public string FullName {  get; set;} = string.Empty;

        public string Email { get; set;} = string.Empty;

        public string? Phone { get; set;} 
        public string? Company { get; set;}
        public string? Notes { get; set;} 
        public string? UtmSource { get; set;}
        public string? UtmMedium { get; set;}
        public string? UtmCampaign { get; set;}

        public DateTime CreatedAt { get; set;} = DateTime.UtcNow;
    }
}
