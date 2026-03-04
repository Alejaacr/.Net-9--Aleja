var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content(@"
<!DOCTYPE html>
<html>
<head>
    <title>.NET 9 Server</title>
    <style>
        body {
            margin: 0;
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            background-image: url('https://pbs.twimg.com/media/GrszpcQXoAAtyUk.jpg');
            background-size: cover;
            background-position: center;
            background-repeat: no-repeat;
            font-family: Arial, sans-serif;
        }

        .box {
            background: rgba(255, 255, 255, 0.9);
            padding: 40px 60px;
            border-radius: 25px;
            border: 4px solid #ff69b4;
            box-shadow: 0px 15px 35px rgba(0,0,0,0.3);
            text-align: center;
            font-size: 22px;
            color: #333;
            backdrop-filter: blur(5px);
        }
    </style>
</head>
<body>
    <div class='box'>
         This is my .NET 9 server 
    </div>
</body>
</html>
", "text/html"));

app.Run();