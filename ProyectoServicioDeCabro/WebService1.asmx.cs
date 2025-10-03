using ProyectoServicioDeCabro.DataSet1TableAdapters;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using ZXing;

namespace ProyectoServicioDeCabro
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WebService1 : System.Web.Services.WebService
    {
        [WebMethod]
        public DatosCliente ObtenerDatosCliente(string cliente, string dni, decimal total)
        {
            var dato = new DatosCliente
            {
                Cliente = cliente,
                Dni = dni,
                Total = total,
                Fecha = DateTime.Now
            };
            var dataset = new DataSet1();
            var adapterTabla = new VentaTableAdapter();
            adapterTabla.Insert(cliente, dni, total, DateTime.Now);
            return dato;
        }

        [WebMethod]
        public byte[] GenerarCodigoDeBarras(string dni)
        {
            try
            {
                var writer = new BarcodeWriter
                {
                    Format = BarcodeFormat.CODE_128,
                    Options = new ZXing.Common.EncodingOptions
                    {
                        Width = 300,
                        Height = 100,
                        Margin = 10
                    }
                };

                using (Bitmap bitmap = writer.Write(dni))
                using (MemoryStream ms = new MemoryStream())
                {
                    bitmap.Save(ms, ImageFormat.Png);
                    return ms.ToArray();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}