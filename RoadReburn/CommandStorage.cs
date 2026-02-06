// namespace RoadReburn;
//
// public class CommandStorage
// {
//     public record TargetParams(string url);
//     
//     public record TargetParamsExpression(string expression);
//
//     public record EmptyParams();
//
//     public readonly static EmptyParams NoParams = new EmptyParams();
//     
//     public record Command(int id, string method, object? @params);
//
//     public static Command OpenWikiCommand()
//     {
//         return new Command(
//             id: (int)CommandType.OpenWiki,
//             method: "Target.createTarget",
//             @params: new TargetParams(url: "https://pl.wikipedia.org/wiki/Wikipedia")
//         );
//     }
//
//     public static Command ReloadPageCommand()
//     {
//         return new Command(
//             id: (int)CommandType.ReloadPAge,
//             method: "Page.reload",
//             @params: NoParams
//         );
//     }
//
//     public static Command ClickButtonCommand()
//     {
//         return new Command(
//             id: (int)CommandType.ClickButton,
//             method: "Runtime.evaluate",
//             @params: new TargetParamsExpression(expression: "document.querySelector(\"#skin-client-pref-vector-feature-custom-font-size-value-0\").click()")
//         );
//     }
//     
//     public static Command ClickButtonCommand1()
//     {
//         return new Command(
//             id: 5,  
//             method: "Runtime.evaluate",
//             @params: new TargetParamsExpression(expression: "document.querySelector(\"#skin-client-pref-vector-feature-custom-font-size-value-0\").click())")
//         );
//     }
//     
//     public static Command ClickButtonCommand2()
//     {
//         return new Command(
//             id: 6,
//             method: "Runtime.evaluate",
//             @params: new TargetParamsExpression(expression: "document.querySelector(\"#skin-client-pref-skin-theme-value-night\").click()")
//         );
//     }
//     
//     public static Command ClickButtonCommand3(string expression)
//     {
//         return new Command(
//             id: 7,
//             method: "Runtime.evaluate",
//             @params: new TargetParamsExpression(expression: expression)
//         );
//     }
// }
