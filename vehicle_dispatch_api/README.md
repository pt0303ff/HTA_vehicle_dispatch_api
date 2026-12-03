# Vehicle Dispatch API
## # 專案說明
這個專案是內網的API，用來提供外網API 的接收端，把資料從外網API 轉送到內網資料庫，並提供資料給外網API。

## Notes
- ps:內網api專用JWT token、金鑰等secret.json資料額外寫出在資料夾內"web.config.txt"檔案內，上IIS時需複製進server資料夾內web.config檔案中(無同步到github上)
- 內網連接外網時候，需修改Dpop__RefreshUri、Dpop__LoginUri內的api url

## 檔案定義

|資料夾／檔案|負責功能|
|-------------|---------|
|Controllers/AuthController.cs|登入、帳號開通、JWT|
|Controllers/TasksController.cs|派車任務查詢|
|Controllers/ExecutionsController.cs|出發、抵達打卡|
|Controllers/SyncController.cs|Flutter 離線同步|
|Data/ApplicationDbContext.cs|SQL Server 資料庫操作|
|DTOs|API 請求及回傳資料格式|
|Models|司機、車輛、任務等資料模型|
|Repositories|資料庫存取邏輯|
|Services|各項功能的業務邏輯|
|Middleware|JWT、例外處理等中介軟體|
Configuration|集中管理資料表及欄位對應|
|Program.cs|API 啟動與服務註冊|
|appsettings.json|系統設定及資料庫連線設定|


|**Controllers** ||
|---|---|
|/InternalAuthController.cs|內部API登入、帳號開通、JWT|
|SystemController.cs|系統健康檢查|
|/InternalDispatchController.cs|內部API 派車任務查詢|
|/InternalDispatchSyncController.cs|內部API 派車任務同步|

|**Service** ||
|---|---|
|/DispatchService.cs|派車任務查詢|
|/Dispatch|
|/DriverDispatchService.cs|司機派車任務查詢|
|/DriverDispatchSyncService.cs|司機派車任務同步|
|/Auth||  
|/DriverAccountProvisioningService.cs|管理員產生司機開通權限|
|/DriverPasswordService.cs |驗證密碼轉Hash|
|/DriverActivationService.cs |司機帳號檢查確認開通|
|/DriverLoginService.cs |司機登入驗證|
|/DriverTokenSettings.cs |JWT Token 設定|
|/JwtTokenService.cs |JWT Token 產生與驗證|
|/RefreshTokenService.cs |Refresh Token 產生與驗證|
|/DriverRefreshService.cs|檢查Refresh Token 是否有效，並產生新的 Access Token|
|/JwtSessionService.cs |確認 JWT 對應的 Session 是否仍有效|
|/DriverLogoutService.cs |司機登出，刪除 Session 與 Refresh Token|
|/DpopNonceService.cs |產生隨機 Nonce，保存 Nonce 的使用狀態，限制 120 秒有效期限，確保同一 Nonce 只能消耗一次。|
|/DpopProofValidationService.cs |驗證 DPoP Jwt格式，檢查 Nonce 是否已使用過，檢查 DPoP Proof 的簽章是否正確。|

|**Configurations** ||
|---|---|
|ApplicationDbContext.cs|資料庫連線設定|
|/Auth||  
|/DriverAppAccountConfiguration.cs|對應帳號資料表|
|/DriverAppRefreshTokenConfiguration.cs |對應refreshToken資料表|
|/DriverAppSessionConfiguration.cs |對應Session資料表|

|**DTOs** ||
|---|---|
|/Auth||  
|/ActivateDriverRequest.cs|司機開通請求資料格式|
|/DriverLoginRequest.cs |登入請求資料格式|
|/DriverLoginResponse.cs |登入回傳資料格式|
|/DriverRefreshRequest.cs |Refresh Token(APP呼叫)請求資料格式|
|/DriverRefreshResponse.cs|Refresh Token(API更新成功)回傳資料格式|
|/DriverLogoutRequest.cs|登出請求資料格式|
|/DpopNonceRequest.cs|DPoP Nonce請求資料格式|
|/Dispatch||
|/DispatchSyncRequest.cs|派車任務同步請求資料格式|
|/DispatchTaskDerailDtos.cs|派車任務詳細資料格式|
|/DispatchTaskDtos.cs|派車任務資料格式|


|**Models** ||
|---|---|
|/Auth||
|/DriverAppAccount.cs|司機帳號資料模型|
|/DriverAppRefreshToken.cs|司機refreshToken資料模型|
|/DriverAppSession.cs|司機Session資料模型|
|/DriverAppPhone.cs|司機手機資料模型|

|**Data** ||
|---|---|
|/ApplicationDbContext.cs|資料庫操作|
|Configurations/|資料表及欄位對應|
|Auth/|帳號資料表對應|
|DriverAppAccountConfiguration.cs|對應帳號資料表|
|DriverAppRefreshTokenConfiguration.cs|對應refreshToken資料表|
|DriverAppSessionConfiguration.cs|對應Session資料表|
|DriverAppPhoneConfiguration.cs|對應司機手機資料表|

|**Middleware** ||
|---|---|
|/DpopResourceValidationMiddleware.cs|DPoP資源API驗證|


