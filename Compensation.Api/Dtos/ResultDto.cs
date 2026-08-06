namespace Compensation.Api.Dtos
{
    public class ResultDto<T>
    {
        public ResultDto(T data)
        {
            Data = data;

        }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        public T? Data { get; set; }

    }
}
