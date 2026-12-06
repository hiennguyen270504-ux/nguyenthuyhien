document.addEventListener('DOMContentLoaded',function(){
 var year=document.getElementById('year'); if(year) year.textContent=new Date().getFullYear();
 var btn=document.getElementById('themeToggle'); if(btn) btn.addEventListener('click',function(){document.body.classList.toggle('high-contrast');});
});
