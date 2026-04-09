using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnoController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            ML.Result result = BL.Alumno.GetAll();
            if (result.Correct)
            {
                return Ok(result.Objects);
            }
            else
            {
                return StatusCode(500, result.ErrorMessage);
            }
        }

        [HttpGet("{idAlumno}")]
        public IActionResult GetById(int idAlumno)
        {
            ML.Result result = BL.Alumno.GetById(idAlumno);
            if (result.Correct)
            {
                return Ok(result.Object); 
            }
            else if (result.ErrorMessage == "Alumno no encontrado")
            {
                return NotFound(result.ErrorMessage);
            }
            else
            {
                return StatusCode(500, result.ErrorMessage);
            }
        }

        [HttpPost]
        public IActionResult Add([FromBody] ML.Alumno alumno)
        {
            ML.Result result = BL.Alumno.Add(alumno);
            if (result.Correct)
            {
                return Ok("Alumno agregado correctamente");
            }
            else
            {
                return StatusCode(500, result.ErrorMessage);
            }
        }

        [HttpPut("{idAlumno}")]
        public IActionResult Update(int idAlumno, [FromBody] ML.Alumno alumno)
        {
            alumno.IdAlumno = idAlumno;
            ML.Result result = BL.Alumno.Update(alumno);

            if (result.Correct)
            {
                return Ok("Alumno actualizado correctamente");
            }
            else if (result.ErrorMessage == "Alumno no encontrado")
            {
                return NotFound(result.ErrorMessage);
            }
            else
            {
                return StatusCode(500, result.ErrorMessage);
            }
        }

        [HttpDelete("{idAlumno}")]
        public IActionResult Delete(int idAlumno)
        {
            ML.Result result = BL.Alumno.Delete(idAlumno);

            if (result.Correct)
            {
                return Ok("Alumno eliminado correctamente");
            }
            else if (result.ErrorMessage == "Alumno no encontrado")
            {
                return NotFound(result.ErrorMessage);
            }
            else
            {
                return StatusCode(500, result.ErrorMessage);
            }
        }
    }

}
