<!DOCTYPE html>
<html lang="zh-Hant">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>包子生產線辨識系統 - 監控戰情室</title>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <style>
        body {
            font-family: 'PingFang TC', 'Microsoft JhengHei', sans-serif;
            background-color: #0d1117;
            color: #c9d1d9;
            margin: 0;
            padding: 20px;
        }
        .header {
            text-align: center;
            border-bottom: 2px solid #30363d;
            padding-bottom: 15px;
            margin-bottom: 25px;
        }
        .header h1 { color: #58a6ff; margin: 0; }
        
        .main-container {
            display: grid;
            grid-template-columns: 1.5fr 1fr;
            gap: 20px;
            max-width: 1200px;
            margin: 0 auto;
        }
        
        /* 影片監控區域 */
        .video-box {
            background: #161b22;
            padding: 15px;
            border-radius: 10px;
            border: 1px solid #30363d;
        }
        video {
            width: 100%;
            border-radius: 6px;
            border: 2px solid #238636;
        }

        /* 數據分析區域 */
        .stats-box {
            background: #161b22;
            padding: 15px;
            border-radius: 10px;
            border: 1px solid #30363d;
        }
        .stat-card {
            background: #0d1117;
            padding: 15px;
            border-left: 5px solid #238636;
            margin-bottom: 15px;
            border-radius: 4px;
        }
        .stat-title { font-size: 14px; color: #8b949e; }
        .stat-value { font-size: 28px; font-weight: bold; color: #39d353; }

        canvas {
            width: 100% !important;
            height: 200px !important;
            margin-top: 10px;
        }
    </style>
</head>
<body>

<div class="header">
    <h1>包子生產線即時辨識系統</h1>
    <p>狀態：<span style="color: #39d353;">● 正常運行中 (Raspberry Pi Edge Node)</span></p>
</div>

<div class="main-container">
    <div class="video-box">
        <h3>即時影像監控 (Camera 01)</h3>
        <video autoplay muted loop controls>
            <source src="demo_trimmed_roboflow_annotated.mp4" type="video/mp4">
            您的瀏覽器不支援播放此影片。
        </video>
    </div>

    <div class="stats-box">
        <h3>產線數據分析</h3>
        
        <div class="stat-card">
            <div class="stat-title">當前偵測包子數 (Bun Count)</div>
            <div class="stat-value" id="currentCount">2</div>
        </div>

        <div class="stat-card">
            <div class="stat-title">辨識準確率 (mAP)</div>
            <div class="stat-value">99.5%</div>
        </div>

        <div class="stat-card">
            <div class="stat-label">產量趨勢圖</div>
            <canvas id="productionChart"></canvas>
        </div>
    </div>
</div>

<script>
    // 初始化 Chart.js 圖表
    const ctx = document.getElementById('productionChart').getContext('2d');
    const productionChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: ['', '', '', '', '', '', '', '', '', ''],
            datasets: [{
                label: '辨識數量',
                data: [1, 2, 2, 3, 2, 2, 1, 3, 2, 2],
                borderColor: '#39d353',
                backgroundColor: 'rgba(57, 211, 83, 0.1)',
                fill: true,
                tension: 0.4
            }]
        },
        options: {
            responsive: true,
            plugins: { legend: { display: false } },
            scales: {
                y: { display: false, beginAtZero: true },
                x: { display: false }
            }
        }
    });

    // 模擬動態更新數據
    setInterval(() => {
        const count = Math.floor(Math.random() * 3) + 1;
        document.getElementById('currentCount').innerText = count;

        productionChart.data.datasets[0].data.shift();
        productionChart.data.datasets[0].data.push(count);
        productionChart.update();
    }, 2000);
</script>

</body>
</html>