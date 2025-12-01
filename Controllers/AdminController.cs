using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoanManagement.Models;
using LoanManagement.Repository.Interfaces;

namespace LoanManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminRepository _adminRepository;

        public AdminController(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        [HttpGet("pending-approvals")]
        public async Task<IActionResult> GetPendingApprovals()
        {
            try
            {
                var pendingUsers = await _adminRepository.GetPendingApprovals();
                return Ok(pendingUsers);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("approve-user/{userId}")]
        public async Task<IActionResult> ApproveUser(int userId)
        {
            try
            {
                await _adminRepository.ApproveUser(userId);
                return Ok(new { message = "User approved successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("reject-user/{userId}")]
        public async Task<IActionResult> RejectUser(int userId)
        {
            try
            {
                await _adminRepository.RejectUser(userId);
                return Ok(new { message = "User rejected successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("customers")]
        public async Task<IActionResult> GetAllCustomers()
        {
            try
            {
                var customers = await _adminRepository.GetAllCustomers();
                return Ok(customers);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("loan-officers")]
        public async Task<IActionResult> GetAllLoanOfficers()
        {
            try
            {
                var officers = await _adminRepository.GetAllLoanOfficers();
                return Ok(officers);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("loan-applications")]
        public async Task<IActionResult> GetAllLoanApplications()
        {
            try
            {
                var applications = await _adminRepository.GetAllLoanApplications();
                return Ok(applications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("assign-background-verification")]
        public async Task<IActionResult> AssignBackgroundVerification([FromBody] AssignmentDTO assignment)
        {
            try
            {
                await _adminRepository.AssignBackgroundVerification(assignment.ApplicationId, assignment.OfficerId);
                return Ok(new { message = "Background verification assigned successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("assign-loan-verification")]
        public async Task<IActionResult> AssignLoanVerification([FromBody] AssignmentDTO assignment)
        {
            try
            {
                await _adminRepository.AssignLoanVerification(assignment.ApplicationId, assignment.OfficerId);
                return Ok(new { message = "Loan verification assigned successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("background-verifications")]
        public async Task<IActionResult> GetAllBackgroundVerifications()
        {
            try
            {
                var verifications = await _adminRepository.GetAllBackgroundVerifications();
                return Ok(verifications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("background-verifications/{id}")]
        public async Task<IActionResult> UpdateBackgroundVerification(int id, [FromBody] BackgroundVerification verification)
        {
            try
            {
                if (id != verification.Id)
                    return BadRequest(new { message = "ID mismatch" });

                await _adminRepository.UpdateBackgroundVerification(verification);
                return Ok(new { message = "Background verification updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("background-verifications/{id}")]
        public async Task<IActionResult> DeleteBackgroundVerification(int id)
        {
            try
            {
                await _adminRepository.DeleteBackgroundVerification(id);
                return Ok(new { message = "Background verification deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("loan-verifications")]
        public async Task<IActionResult> GetAllLoanVerifications()
        {
            try
            {
                var verifications = await _adminRepository.GetAllLoanVerifications();
                return Ok(verifications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("loan-verifications/{id}")]
        public async Task<IActionResult> UpdateLoanVerification(int id, [FromBody] LoanVerification verification)
        {
            try
            {
                if (id != verification.Id)
                    return BadRequest(new { message = "ID mismatch" });

                await _adminRepository.UpdateLoanVerification(verification);
                return Ok(new { message = "Loan verification updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("loan-verifications/{id}")]
        public async Task<IActionResult> DeleteLoanVerification(int id)
        {
            try
            {
                await _adminRepository.DeleteLoanVerification(id);
                return Ok(new { message = "Loan verification deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("help-reports")]
        public async Task<IActionResult> GetAllHelpReports()
        {
            try
            {
                var reports = await _adminRepository.GetAllHelpReports();
                return Ok(reports);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("help-reports/{id}")]
        public async Task<IActionResult> UpdateHelpReport(int id, [FromBody] HelpReport report)
        {
            try
            {
                if (id != report.Id)
                    return BadRequest(new { message = "ID mismatch" });

                var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                report.ResolvedByAdminId = adminId;
                report.ResolvedAt = DateTime.UtcNow;

                await _adminRepository.UpdateHelpReport(report);
                return Ok(new { message = "Help report updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("feedback-questions")]
        public async Task<IActionResult> GetAllFeedbackQuestions()
        {
            try
            {
                var questions = await _adminRepository.GetAllFeedbackQuestions();
                return Ok(questions);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("feedback-questions")]
        public async Task<IActionResult> CreateFeedbackQuestion([FromBody] FeedbackQuestion question)
        {
            try
            {
                var createdQuestion = await _adminRepository.CreateFeedbackQuestion(question);
                return Ok(createdQuestion);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("feedback-questions/{id}")]
        public async Task<IActionResult> UpdateFeedbackQuestion(int id, [FromBody] FeedbackQuestion question)
        {
            try
            {
                if (id != question.Id)
                    return BadRequest(new { message = "ID mismatch" });

                var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                question.UpdatedByAdminId = adminId;

                await _adminRepository.UpdateFeedbackQuestion(question);
                return Ok(new { message = "Feedback question updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("feedback-questions/{id}")]
        public async Task<IActionResult> DeleteFeedbackQuestion(int id)
        {
            try
            {
                await _adminRepository.DeleteFeedbackQuestion(id);
                return Ok(new { message = "Feedback question deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("customer-feedback")]
        public async Task<IActionResult> GetAllCustomerFeedback()
        {
            try
            {
                var feedback = await _adminRepository.GetAllCustomerFeedback();
                return Ok(feedback);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class AssignmentDTO
    {
        public int ApplicationId { get; set; }
        public int OfficerId { get; set; }
    }
}