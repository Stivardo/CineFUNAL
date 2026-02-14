using CineFUNAL.BLL;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CineFUNAL.DAL
{
    internal class Conexion 
    {
        string CadenaConexion = "Server=127.0.0.1;User=usuario;Password=Stefanie-777;Port=3306;database=cine";

        public void GuardarUsuario(Usuario user)
        {
            MySqlConnection coneccion = new MySqlConnection(CadenaConexion);
            coneccion.Open();
            string Query = "INSERT INTO `cine`.`usuarios` (`Usuario`, `Password`, `Telefono`, `DNI`, `Correo`, `Genero`) VALUES ('"+user.User+"', '"+user.Password+"', '"+user.Telefono+"', '"+user.DNI+"', '"+user.Correo+"', '"+user.Genero+"');";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, coneccion);
            mySqlCommand.ExecuteNonQuery();
            coneccion.Close();
        }
        public void BuscarUsuario(Usuario user,string usuario)
        {
            MySqlConnection coneccion = new MySqlConnection(CadenaConexion);
            coneccion.Open();
            string Query = "SELECT IdUsuario,Usuario,Password,Telefono,DNI,Correo,Genero FROM usuarios WHERE usuario = '" + usuario + "';";
            try
            {
                MySqlCommand mySqlCommand = new MySqlCommand(Query, coneccion);
                MySqlDataReader reader = mySqlCommand.ExecuteReader();
                if (reader.HasRows)
                {
                    // While
                    while (reader.Read())
                    {
                        user.IdUser = reader.GetInt32("IdUsuario");
                        user.User = reader.GetString("Usuario");
                        user.Password = reader.GetString("Password");
                        user.Telefono = reader.GetString("Telefono");
                        user.DNI = reader.GetString("DNI");
                        user.Correo = reader.GetString("Correo");
                        user.Genero = reader.GetString("Genero");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex.Message, "Aviso del sistema");
            }
        }
        public void Actualizar(Usuario User,int IdUsuario)
        {
            MySqlConnection coneccion = new MySqlConnection(CadenaConexion);
            coneccion.Open();
            string Query = "UPDATE `cine`.`usuarios` SET `Usuario`='"+User.User+"', `Password`='"+User.Password+"', `Telefono`='"+User.Telefono+"', `DNI`='"+User.DNI+"', `Correo`='"+User.Correo+"', `Genero`='"+User.Genero+"' WHERE  `IdUsuario`="+IdUsuario+";";
            MySqlCommand mySqlCommand = new MySqlCommand(Query, coneccion);
            mySqlCommand.ExecuteNonQuery();
            coneccion.Close();
        }
    }
}
