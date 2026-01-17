namespace StudentAPI.DTOs
{
    //DTOs are objects used to transfer data between the server and client.
    //Unlike models, DTOs are often simplified versions of models meant to expose only the required properties to the client
    public class StudentDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
}