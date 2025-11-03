using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAO;
using System.Security.Cryptography;

namespace BUS
{
    public class NguoiDung_BUS
    {
        static string GetMd5Hash(MD5 md5Hash, string input)
        {

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }
        public static NguoiDung_DTO LayNguoiDung(string ten, string matkhau)
        {
            MD5 md5Hash = MD5.Create();
            string matkhau_mahoa = GetMd5Hash(md5Hash, matkhau);
            return NguoiDung_DAO.LayNguoiDung(ten, matkhau_mahoa);
        }
        //Cập nhật Mật khẩu
        public static bool CapNhatMatKhau(string ten, string matkhauMoi)
        {
            using (MD5 md5 = MD5.Create())
            {
                string matkhau_mahoa = GetMd5Hash(md5, matkhauMoi);

                NguoiDung_DTO nd = new NguoiDung_DTO
                {
                    STen = ten,
                    SMatKhau = matkhau_mahoa
                };

                return NguoiDung_DAO.CapNhatNguoiDung(nd);
            }
        }

        
    }
}
