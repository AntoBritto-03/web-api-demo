using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;


namespace WEB_API.Properties.Models
{
    public class Users
    {
        [Key]
        public int ID{get;set;}
        [Required]
        public string Name{get;set;}=null!;
        public string Email{get;set;}=null!;
        public string[] Languages{get;set;}=null!;
        public DateTime DOB{get;set;}
    }
}