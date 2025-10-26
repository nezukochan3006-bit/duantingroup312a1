# Code được sử dụng là code python ( tạo tách từng đoạn code với nhau) và phải dán được trên Visual Studio Code
from flask import Flask, render_template

app = Flask(__name__)

@app.route('/')
def index():
    return render_template('index.html')

if __name__ == '__main__':
    app.run(debug=True)