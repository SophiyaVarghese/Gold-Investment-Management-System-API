
using GoldRateAPI.DTOs;
using GoldRateAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using System.Numerics;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GoldRateAPI.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public int GoldRateId { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal GoldGrams { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime MaturityDate { get; set; }
        public string Status { get; set; } = "Active";

        public DateTime? RedeemedAt { get; set; }

        public int CycleNumber { get; set; } = 1;

        public string PaymentRef { get; set; } = string.Empty;
    }
}

