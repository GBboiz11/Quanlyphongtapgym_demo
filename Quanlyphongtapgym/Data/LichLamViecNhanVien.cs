using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Quanlyphongtapgym.Data
{
    public partial class LichLamViecNhanVien
    {
        public int MaLich { get; set; }          // PK (identity trong SQL)

        public int MaNhanVien { get; set; }      // FK -> NhanVien

        public DateOnly NgayLam { get; set; }    // map với cột date

        public int MaCa { get; set; }            // FK -> CaLam

        public string? GhiChu { get; set; }

        [BindNever]
        [ValidateNever]
        public virtual NhanVien? MaNhanVienNavigation { get; set; }

        [BindNever]
        [ValidateNever]
        public virtual CaLam? MaCaNavigation { get; set; }
    }

}
