using System.Reflection.Metadata;
using static System.Net.Mime.MediaTypeNames;

internal class Program
{
    private static object result;
    private static object do_sample;

    public static int max_length { get; private set; }
    public static int min_length { get; private set; }

    private static int Main(string[] args)
    {
        object value = from fastapi import FastAPI
                       from pydantic import BaseModel
        from transformers import pipeline
;
        app = FastAPI()

summarizer = pipeline("summarization")
str

@app.post("/summarize")
def summarize(text: Text):
    result = summarizer(
        text.content,
        max_length = 120,
        min_length = 40,
        do_sample = False
    )
    return { }
    }

    private static object summarizer(object content, int v1, int v2, object v3)
    {
        throw new NotImplementedException();
    }

    private static object summarizer(object content, int v1, object value, object v2)
    {
        throw new NotImplementedException();
    }

    private static object summarizer(object content, object value1, object value2, object v)
    {
        throw new NotImplementedException();
    }

    private static object summarizer(object content, object value1, object value2, object value3)
    {
        throw new NotImplementedException();
    }
}

class Text(BaseModel) :
    content: 