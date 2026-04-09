namespace BL
{
    public class Alumno
    {
        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.AlumnoAngularContext context = new DL.AlumnoAngularContext())
                {
                    var alumnos = context.Alumnos.ToList();

                    result.Objects = alumnos.Cast<object>().ToList();
                    result.Correct = true;
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }

        public static ML.Result GetById(int idAlumno)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.AlumnoAngularContext context = new DL.AlumnoAngularContext())
                {
                    var alumno = context.Alumnos.Find(idAlumno);

                    if (alumno != null)
                    {
                        result.Object = alumno;
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Alumno no encontrado";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }
        public static ML.Result Add(ML.Alumno alumno)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.AlumnoAngularContext context = new DL.AlumnoAngularContext())
                {
                    context.Alumnos.Add(new DL.Alumno
                    {
                        Nombre = alumno.Nombre,
                        ApellidoPaterno = alumno.ApellidoPaterno,
                        ApellidoMaterno = alumno.ApellidoMaterno,
                        Edad = alumno.Edad,
                        Email = alumno.Email
                    });
                    context.SaveChanges();
                    result.Correct = true;
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }
        public static ML.Result Update(ML.Alumno alumno)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.AlumnoAngularContext context = new DL.AlumnoAngularContext())
                {
                    var existing = context.Alumnos.Find(alumno.IdAlumno);
                    if (existing != null)
                    {
                        existing.Nombre = alumno.Nombre;
                        existing.ApellidoPaterno = alumno.ApellidoPaterno;
                        existing.ApellidoMaterno = alumno.ApellidoMaterno;
                        existing.Edad = alumno.Edad;
                        existing.Email = alumno.Email;

                        context.SaveChanges();
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Alumno no encontrado";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }

        public static ML.Result Delete(int idAlumno)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.AlumnoAngularContext context = new DL.AlumnoAngularContext())
                {
                    var alumno = context.Alumnos.Find(idAlumno);
                    if (alumno != null)
                    {
                        context.Alumnos.Remove(alumno);
                        context.SaveChanges();
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Alumno no encontrado";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }
    }
}
