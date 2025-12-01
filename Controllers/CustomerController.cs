using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoanManagement.DTOs;
using LoanManagement.Models;
using LoanManagement.Repository.Interfaces;

namespace LoanManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var customer = await _customerRepository.GetCustomerProfile(userId);

                if (customer == null)
                    return NotFound(new { message = "Customer profile not found" });

                return Ok(new
                {
                    customer.Id,
                    customer.User.FirstName,
                    customer.User.LastName,
                    customer.User.Email,
                    customer.User.PhoneNumber,
                    customer.Address,
                    customer.City,
                    customer.State,
                    customer.ZipCode,
                    customer.DateOfBirth,
                    customer.SSN,
                    customer.AnnualIncome,
                    customer.EmploymentStatus,
                    customer.EmployerName
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] CustomerProfileDTO profileDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var customer = await _customerRepository.GetCustomerProfile(userId);

                if (customer == null)
                    return NotFound(new { message = "Customer profile not found" });

                // Update fields
                customer.Address = profileDto.Address;
                customer.City = profileDto.City;
                customer.State = profileDto.State;
                customer.ZipCode = profileDto.ZipCode;
                customer.DateOfBirth = profileDto.DateOfBirth;
                customer.SSN = profileDto.SSN;
                customer.AnnualIncome = profileDto.AnnualIncome;
                customer.EmploymentStatus = profileDto.EmploymentStatus;
                customer.EmployerName = profileDto.EmployerName;

                // Update user info
                customer.User.FirstName = profileDto.FirstName;
                customer.User.LastName = profileDto.LastName;
                customer.User.PhoneNumber = profileDto.PhoneNumber;

                await _customerRepository.UpdateCustomerProfile(customer);
                return Ok(new { message = "Profile updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("apply-loan")]
        public async Task<IActionResult> ApplyForLoan([FromBody] LoanApplicationDTO loanDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var customer = await _customerRepository.GetCustomerProfile(userId);

                if (customer == null)
                    return NotFound(new { message = "Customer profile not found" });

                if (!Enum.TryParse<LoanType>(loanDto.LoanType, out var loanType))
                    return BadRequest(new { message = "Invalid loan type" });

                var application = new LoanApplication
                {
                    CustomerId = customer.Id,
                    LoanType = loanType,
                    LoanAmount = loanDto.LoanAmount,
                    LoanTermMonths = loanDto.LoanTermMonths,
                    Purpose = loanDto.Purpose,
                    Description = loanDto.Description
                };

                var createdApplication = await _customerRepository.CreateLoanApplication(application);
                return Ok(new { message = "Loan application submitted successfully", applicationId = createdApplication.Id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("loan-applications")]
        public async Task<IActionResult> GetLoanApplications()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var customer = await _customerRepository.GetCustomerProfile(userId);

                if (customer == null)
                    return NotFound(new { message = "Customer profile not found" });

                var applications = await _customerRepository.GetCustomerLoanApplications(customer.Id);
                return Ok(applications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("loan-applications/{id}")]
        public async Task<IActionResult> GetLoanApplicationDetails(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var customer = await _customerRepository.GetCustomerProfile(userId);

                if (customer == null)
                    return NotFound(new { message = "Customer profile not found" });

                var application = await _customerRepository.GetLoanApplicationDetails(id, customer.Id);
                if (application == null)
                    return NotFound(new { message = "Loan application not found" });

                return Ok(application);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("help-section")]
        public async Task<IActionResult> GetHelpSection()
        {
            try
            {
                var helpReports = await _customerRepository.GetHelpSection();
                return Ok(helpReports);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("help-report")]
        public async Task<IActionResult> CreateHelpReport([FromBody] HelpReportDTO reportDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

                var report = new HelpReport
                {
                    UserId = userId,
                    Subject = reportDto.Subject,
                    Description = reportDto.Description,
                    Category = reportDto.Category
                };

                var createdReport = await _customerRepository.CreateHelpReport(report);
                return Ok(new { message = "Help report submitted successfully", reportId = createdReport.Id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("feedback-questions")]
        public async Task<IActionResult> GetFeedbackQuestions()
        {
            try
            {
                var questions = await _customerRepository.GetActiveFeedbackQuestions();
                return Ok(questions);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("submit-feedback")]
        public async Task<IActionResult> SubmitFeedback([FromBody] FeedbackDTO feedbackDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var customer = await _customerRepository.GetCustomerProfile(userId);

                if (customer == null)
                    return NotFound(new { message = "Customer profile not found" });

                var feedback = new Feedback
                {
                    CustomerId = customer.Id,
                    QuestionId = feedbackDto.QuestionId,
                    Response = feedbackDto.Response,
                    Rating = feedbackDto.Rating,
                    Comments = feedbackDto.Comments
                };

                var submittedFeedback = await _customerRepository.SubmitFeedback(feedback);
                return Ok(new { message = "Feedback submitted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class CustomerProfileDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string SSN { get; set; }
        public decimal AnnualIncome { get; set; }
        public string EmploymentStatus { get; set; }
        public string EmployerName { get; set; }
    }

    public class HelpReportDTO
    {
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
    }

    public class FeedbackDTO
    {
        public int QuestionId { get; set; }
        public string Response { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; }
    }
}