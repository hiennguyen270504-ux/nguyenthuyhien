// Exercise 9.5 – Responding to load events; also useful for Exercise 9.6 debugging
var boxClass = 'movingDiv';
function outputBox(num) {
 var box = "<div class='" + boxClass + "' id='div" + num + "'>";
 box += "This is div " + num;
 box += "</div>";
 return box;
}
window.addEventListener('load', function () {
 console.log('Window load event fired. All page resources are loaded.');
 var status=document.getElementById('loadStatus');
 if(status) status.textContent='Page and resources loaded successfully.';
});
