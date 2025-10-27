namespace exemploAula.DTOs
{
    public class ThreadResponseDTO
    {
        public int id { get; set; }
        public string objetivo { get; set; }
        public string mensagem { get; set; }
        public List<MessageResponseDTO> messages { get; set; } = new List<MessageResponseDTO>();
    }

    //ThreadResponseDTO (com id) → usado para responder.
}
