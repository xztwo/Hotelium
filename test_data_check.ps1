# Скрипт для проверки тестовых данных
Write-Host "=== Проверка тестовых данных ===" -ForegroundColor Green

# Проверяем подключение к PostgreSQL
$connectionString = "Host=localhost;Database=userdb;Username=postgres;Password=123456"

try {
    # Проверяем пользователей
    Write-Host "`n1. Проверяем пользователей (Auth):" -ForegroundColor Yellow
    $query = "SELECT COUNT(*) as count FROM \"Users\";"
    $result = psql -h localhost -U postgres -d userdb -c $query 2>$null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Пользователей в базе: $result" -ForegroundColor Green
    } else {
        Write-Host "Ошибка при проверке пользователей" -ForegroundColor Red
    }

    # Проверяем клиентов
    Write-Host "`n2. Проверяем клиентов (Client):" -ForegroundColor Yellow
    $query = "SELECT COUNT(*) as count FROM \"Clients\";"
    $result = psql -h localhost -U postgres -d clientdb -c $query 2>$null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Клиентов в базе: $result" -ForegroundColor Green
    } else {
        Write-Host "Ошибка при проверке клиентов" -ForegroundColor Red
    }

    # Проверяем комнаты
    Write-Host "`n3. Проверяем комнаты (RoomControl):" -ForegroundColor Yellow
    $query = "SELECT COUNT(*) as count FROM \"Rooms\";"
    $result = psql -h localhost -U postgres -d roomdb -c $query 2>$null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Комнат в базе: $result" -ForegroundColor Green
    } else {
        Write-Host "Ошибка при проверке комнат" -ForegroundColor Red
    }

    # Проверяем услуги
    Write-Host "`n4. Проверяем услуги (Accom):" -ForegroundColor Yellow
    $query = "SELECT COUNT(*) as count FROM accom.\"ServiceCatalogs\";"
    $result = psql -h localhost -U postgres -d accomdb -c $query 2>$null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Услуг в базе: $result" -ForegroundColor Green
    } else {
        Write-Host "Ошибка при проверке услуг" -ForegroundColor Red
    }

    # Проверяем проживания
    Write-Host "`n5. Проверяем проживания (Accom):" -ForegroundColor Yellow
    $query = "SELECT COUNT(*) as count FROM accom.\"Accommodations\";"
    $result = psql -h localhost -U postgres -d accomdb -c $query 2>$null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Проживаний в базе: $result" -ForegroundColor Green
    } else {
        Write-Host "Ошибка при проверке проживаний" -ForegroundColor Red
    }

    # Проверяем бронирования
    Write-Host "`n6. Проверяем бронирования (Booking):" -ForegroundColor Yellow
    $query = "SELECT COUNT(*) as count FROM \"BookingRecords\";"
    $result = psql -h localhost -U postgres -d bookingdb -c $query 2>$null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Бронирований в базе: $result" -ForegroundColor Green
    } else {
        Write-Host "Ошибка при проверке бронирований" -ForegroundColor Red
    }

} catch {
    Write-Host "Ошибка при выполнении проверки: $_" -ForegroundColor Red
}

Write-Host "`n=== Проверка завершена ===" -ForegroundColor Green 