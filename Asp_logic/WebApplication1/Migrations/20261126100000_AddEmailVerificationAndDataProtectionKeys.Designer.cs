using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using WebApplication1.Data;

#nullable disable

namespace WebApplication1.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261126100000_AddEmailVerificationAndDataProtectionKeys")]
partial class AddEmailVerificationAndDataProtectionKeys
{
}
