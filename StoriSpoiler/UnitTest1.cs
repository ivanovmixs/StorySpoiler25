using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using IdeaCenterExamPrep.Models;

namespace IdeaCenterExamPrep
{
    [TestFixture]
    public class UnitTests1
    {
        private RestClient client;
        private static string lastCreatedStoryId;
        private const string BaseUrl = "https://d3s5nxhwblsjbi.cloudfront.net";
        private const string StaticToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJKd3RTZXJ2aWNlQWNjZXNzVG9rZW4iLCJqdGkiOiI2YjAxMTg3Zi1hNGJkLTQ3ZjMtODJmZi05ODFjZjQyZTJiZGEiLCJpYXQiOiIwOC8xNi8yMDI1IDA2OjM1OjQyIiwiVXNlcklkIjoiYTJhN2JjMTAtODMyZS00MTE1LThlMDMtMDhkZGRiMWExM2YzIiwiRW1haWwiOiJra0B5b3BtYWlsLmNvbSIsIlVzZXJOYW1lIjoia2siLCJleHAiOjE3NTUzNDc3NDIsImlzcyI6IlN0b3J5U3BvaWxfQXBwX1NvZnRVbmkiLCJhdWQiOiJTdG9yeVNwb2lsX1dlYkFQSV9Tb2Z0VW5pIn0.EyGtXqK97IAcp_7dkGBYafxwIMEp3u0nunVNSAqSsXI";

        [OneTimeSetUp]
        public void Setup()
        {
            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(StaticToken)
            };
            client = new RestClient(options);
        }

        [Test, Order(1)]
        public void CreateStory_WithRequiredFields_ShouldReturnSuccess()
        {
            var storyRequest = new StoryDTO
            {
                Title = "Test Story",
                Description = "This is a test story description.",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(storyRequest);
            var response = client.Execute(request);
            var createResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(createResponse?.StoryId, Is.Not.Null.And.Not.Empty);
            Assert.That(createResponse?.Msg, Is.EqualTo("Successfully created!"));

            lastCreatedStoryId = createResponse!.StoryId!;
        }

        [Test, Order(2)]
        public void EditStory_ShouldReturnSuccess()
        {
            var editRequest = new
            {
                Title = "Updated Story Title",
                Description = "This is an updated test story description.",
                Url = ""
            };

           
            var request = new RestRequest($"/api/Story/Edit/{lastCreatedStoryId}", Method.Put);
            request.AddJsonBody(editRequest);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Does.Contain("Successfully edited"));
        }

        [Test, Order(3)]
        public void GetAllStories_ShouldReturnNonEmptyList()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);
            var response = client.Execute(request);
            var stories = JsonSerializer.Deserialize<List<ApiResponseDTO>>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(stories, Is.Not.Null);
            Assert.That(stories, Is.Not.Empty);
        }

        [Test, Order(4)]
        public void DeleteStory_ShouldReturnSuccess()
        {
            var request = new RestRequest($"/api/Story/Delete/{lastCreatedStoryId}", Method.Delete);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Does.Contain("Deleted successfully!"));
        }


        [Test, Order(5)]
        public void CreateStory_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var storyRequest = new StoryDTO
            {
                Title = "",
                Description = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(storyRequest);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        [Order(6)]
        public void EditNonExistingStory_ShouldReturnNotFound()
        {
            
            string nonExistingStoryId = "non-existing-id-123";

            
            var request = new RestRequest($"/api/Story/Edit", Method.Put);
            request.AddJsonBody(new
            {
                Id = nonExistingStoryId,
                Title = "New Title",
                Description = "New Description"
            });

            
            var response = this.client.Execute(request);

            
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

           
            if (!string.IsNullOrWhiteSpace(response.Content))
            {
                var editResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
                
                Assert.That(editResponse.Msg, Does.Contain("No spoilers..."));
            }
        }


        [Test]
        [Order(7)]
        public void DeleteNonExistingStory_ShouldReturnBadRequest()
        {
            string nonExistingStoryId = "123"; 
            var request = new RestRequest($"/api/Story/Delete/{nonExistingStoryId}", Method.Delete);

            var response = client.Execute(request);

            
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            
            Assert.That(response.Content, Does.Contain("Unable to delete this story spoiler!"));
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            client?.Dispose();
        }
    }
}
