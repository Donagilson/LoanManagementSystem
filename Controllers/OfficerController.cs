using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoanManagement.DTOs;
using LoanManagement.Repository.Interfaces;

namespace LoanManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "LoanOfficer")]
    public class OfficerController : ControllerBase
    {
        private readonly ILoanRepository _loanRepository;

        public OfficerController(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        [HttpGet("assigned-loan-requests")]
        public async Task<IActionResult> GetAssignedLoanRequests()
        {
            try
            {
                var officerId = GetOfficerId();
                var loanRequests = await _loanRepository.GetAssignedLoanRequests(officerId);
                return Ok(loanRequests);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("assigned-background-verifications")]
        public async Task<IActionResult> GetAssignedBackgroundVerifications()
        {
            try
            {
                var officerId = GetOfficerId();
                var verifications = await _loanRepository.GetAssignedBackgroundVerifications(officerId);
                return Ok(verifications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("assigned-loan-verifications")]
        public async Task<IActionResult> GetAssignedLoanVerifications()
        {
            try
            {
                var officerId = GetOfficerId();
                var verifications = await _loanRepository.GetAssignedLoanVerifications(officerId);
                return Ok(verifications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("background-verifications/{id}/update")]
        public async Task<IActionResult> UpdateBackgroundVerification(int id, [FromBody] VerificationUpdateDTO updateDto)
        {
            try
            {
                var officerId = GetOfficerId();
                await _loanRepository.UpdateBackgroundVerificationDetails(id, updateDto, officerId);
                return Ok(new { message = "Background verification updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("loan-verifications/{id}/update")]
        public async Task<IActionResult> UpdateLoanVerification(int id, [FromBody] VerificationUpdateDTO updateDto)
        {
            try
            {
                var officerId = GetOfficerId();
                await _loanRepository.UpdateLoanVerificationDetails(id, updateDto, officerId);
                return Ok(new { message = "Loan verification updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("help-reports")]
        public async Task<IActionResult> GetHelpReports()
        {
            try
            {
                var reports = await _loanRepository.GetHelpReports();
                return Ok(reports);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private int GetOfficerId()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            // In a real implementation, you would fetch the officerId from the database using userId
            return userId; // This is simplified - you should map UserId to OfficerId
        }
    }
}