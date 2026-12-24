var $time = $('#live-time'),
    $ampmOut = $('#ampm');

function update(){
  var date = new Date();
  
  var ampm = date.getHours() < 12
             ? 'ق ظ'
             : 'ب ظ';

  var hours = date.getHours() < 10
        ? '0' + date.getHours()
        : date.getHours();
  
  var minutes = date.getMinutes() < 10 
                ? '0' + date.getMinutes() 
                : date.getMinutes();
  
  var seconds = date.getSeconds() < 10 
                ? '0' + date.getSeconds() 
                : date.getSeconds();

  
    $time.text(hours + " : " + minutes + " : " + seconds);
    $ampmOut.text(ampm);
} 

update();
window.setInterval(update, 1000);