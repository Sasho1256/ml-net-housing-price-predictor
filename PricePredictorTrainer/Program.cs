using System.Reflection;
using Microsoft.ML;
using price_predictor_training;

const string DATA_PATH = "Data/boston.csv";
const string MODEL_PATH = "Result/model.zip";

var ml = new MLContext(seed: 1);

var data = ml.Data.LoadFromTextFile<HousingData>(DATA_PATH, hasHeader: true, separatorChar: ',');

var split = ml.Data.TrainTestSplit(data, testFraction: 0.2);

var pipeline = ml.Transforms.Concatenate(
    "Features",
    nameof(HousingData.CRIM),
    nameof(HousingData.ZN),
    nameof(HousingData.INDUS),
    nameof(HousingData.CHAS),
    nameof(HousingData.NOX),
    nameof(HousingData.RM),
    nameof(HousingData.AGE),
    nameof(HousingData.DIS),
    nameof(HousingData.RAD),
    nameof(HousingData.TAX),
    nameof(HousingData.PTRATIO),
    nameof(HousingData.LSTAT)
).Append(ml.Regression.Trainers.FastForest(
    labelColumnName: "MEDV",
    featureColumnName: "Features",
    numberOfLeaves: 20,
    numberOfTrees: 100,
    minimumExampleCountPerLeaf: 10
    ));

System.Console.WriteLine("Trainig started...");
var model = pipeline.Fit(split.TrainSet);
System.Console.WriteLine("Trainig complete.");

System.Console.WriteLine("Evaluation started...");
var predictions = model.Transform(split.TestSet);
var evalMetrics = ml.Regression.Evaluate(predictions, labelColumnName: "MEDV");
System.Console.WriteLine("Evaluation complete.");

System.Console.WriteLine($"RMSE: {evalMetrics.RootMeanSquaredError}");
System.Console.WriteLine($"R^2: {evalMetrics.RSquared}");

ml.Model.Save(model, data.Schema, MODEL_PATH);
System.Console.WriteLine($"Model saved to {MODEL_PATH}");
