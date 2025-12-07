using Microsoft.ML;
using price_predictor_api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var ml = new MLContext();
System.Console.WriteLine(File.Exists("Model/model.zip"));
var model = ml.Model.Load("Model/model.zip", out _);
var predictionEngine = ml.Model.CreatePredictionEngine<HousingInputDTO, HousingOutputDTO>(model);

builder.Services.AddSingleton(predictionEngine);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("api/predict", (HousingInputDTO input, PredictionEngine<HousingInputDTO, HousingOutputDTO> engine) =>
{
    var prediction = engine.Predict(input);
    return Results.Ok(new { predictedPrice = prediction.Price });
});

app.Run();
