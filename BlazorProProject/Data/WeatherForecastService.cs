namespace BlazorProProject.Data;
public class WeatherForecastService{
private static readonly string[] Summary={"Cold","Warm","Hot","Rainy"};
public Task<WeatherForecast[]> GetForecastAsync(){
var r=new Random();
return Task.FromResult(Enumerable.Range(1,5).Select(i=>new WeatherForecast{
Date=DateTime.Now.AddDays(i),
TemperatureC=r.Next(-5,40),
Summary=Summary[r.Next(Summary.Length)]
}).ToArray());
}}