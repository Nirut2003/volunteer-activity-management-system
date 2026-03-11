using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Interfaces;
using Project.Models;
using OfficeOpenXml;
using System.Text;

namespace Project.Controllers.Api
{
    [ApiController]
    [Route("api/students/import")]
    [Authorize(Roles = "Manager")]
    public class StudentImportApiController : ControllerBase
    {
        private readonly IStudentRepository _studentRepo;

        public StudentImportApiController(IStudentRepository studentRepo)
        {
            _studentRepo = studentRepo;
        }

        [HttpPost]
        public async Task<IActionResult> ImportStudent([FromForm] IFormFile studentDataFile)
        {
            if (studentDataFile == null || studentDataFile.Length == 0)
                return BadRequest("ไม่พบไฟล์");

            var extension = Path.GetExtension(studentDataFile.FileName).ToLower();
            var successList = new List<string>();
            var failList = new List<string>();

            try
            {
                // EXCEL
                if (extension == ".xlsx" || extension == ".xls")
                {
                    using var stream = new MemoryStream();
                    await studentDataFile.CopyToAsync(stream);

                    using var package = new ExcelPackage(stream);
                    var worksheet = package.Workbook.Worksheets[0];
                    var rowCount = worksheet.Dimension.Rows;

                    // เริ่มจากแถวที่ 2 
                    for (int row = 2; row <= rowCount; row++)
                    {
                        try
                        {

                            var name = worksheet.Cells[row, 2].Text.Trim();
                            var surname = worksheet.Cells[row, 3].Text.Trim();
                            var username = worksheet.Cells[row, 4].Text.Trim();
                            var password = worksheet.Cells[row, 5].Text.Trim();
                            var yearText = worksheet.Cells[row, 6].Text.Trim();

                            // ตรวจสอบว่าข้อมูลไม่ว่าง
                            if (string.IsNullOrWhiteSpace(username) ||
                                string.IsNullOrWhiteSpace(password))
                            {
                                failList.Add($"แถวที่ {row} - ข้อมูล username หรือ password ว่างเปล่า");
                                continue;
                            }

                            // แปลง year เป็น int
                            if (!int.TryParse(yearText, out int year))
                            {
                                failList.Add($"แถวที่ {row} - year ไม่ถูกต้อง ({yearText})");
                                continue;
                            }

                            var student = new StudentModel
                            {
                                Name = name,
                                Surname = surname,
                                Username = username,
                                Password = password,
                                Year = year
                            };

                            await _studentRepo.AddStudentAsync(student);
                            successList.Add($"{student.Username} - {student.Name} {student.Surname}");
                        }
                        catch (Exception ex)
                        {
                            failList.Add($"แถวที่ {row} - {ex.Message}");
                        }
                    }  
                }

                //CSV
                else if (extension == ".csv")
                {
                    using var reader = new StreamReader(studentDataFile.OpenReadStream(), Encoding.UTF8);
                    int row = 0;

                    while (!reader.EndOfStream)
                    {
                        var line = await reader.ReadLineAsync();
                        row++;

                        // ข้ามแถว header
                        if (row == 1) continue;

                        try
                        {
                            var cols = line.Split(',');

                            // ตรวจสอบจำนวนคอลัมน์
                            if (cols.Length < 6)
                            {
                                failList.Add($"แถวที่ {row} - จำนวนคอลัมน์ไม่ครบ");
                                continue;
                            }

                            var name = cols[1].Trim();
                            var surname = cols[2].Trim();
                            var username = cols[3].Trim();
                            var password = cols[4].Trim();
                            var yearText = cols[5].Trim();

                            // ตรวจสอบข้อมูลจำเป็น
                            if (string.IsNullOrWhiteSpace(username) ||
                                string.IsNullOrWhiteSpace(password))
                            {
                                failList.Add($"แถวที่ {row} - ข้อมูล username หรือ password ว่างเปล่า");
                                continue;
                            }

                            if (!int.TryParse(yearText, out int year))
                            {
                                failList.Add($"แถวที่ {row} - year ไม่ถูกต้อง ({yearText})");
                                continue;
                            }

                            var student = new StudentModel
                            {
                                Name = name,
                                Surname = surname,
                                Username = username,
                                Password = password,
                                Year = year
                            };

                            await _studentRepo.AddStudentAsync(student);
                            successList.Add($"{student.Username} - {student.Name} {student.Surname}");
                        }
                        catch (Exception ex)
                        {
                            failList.Add($"แถวที่ {row} - {ex.Message}");
                        }
                    }
                }
                else
                {
                    return BadRequest("รองรับเฉพาะไฟล์ CSV, XLS, XLSX");
                }

                return Ok(new
                {
                    successCount = successList.Count,
                    failCount = failList.Count,
                    successList,
                    failList
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"เกิดข้อผิดพลาด: {ex.Message}");
            }
        }
    }
}