import "./ChildInfoStyle.css"


export default function ChildInfo(){
    
  const openFirstButton = () => {
    window.open("https://docs.google.com/forms/d/e/1FAIpQLSfNuL4kEMGGiHF2aBXhmS4X-HS_mIxB_mBeXyRLlPQZ8aU4cw/viewform?fbclid=IwY2xjawPlVmNleHRuA2FlbQIxMABicmlkETBqTVFrSnozaEx4OG43SkpHc3J0YwZhcHBfaWQQMjIyMDM5MTc4ODIwMDg5MgABHirDfEPTJd4QiA8DpLLFMH0yjdAmMnZxFLWekqjm9cXkOqfN3ri-ENRb6MDQ_aem_dsrVKvOyvYgrSXpW1C8MlQ.google.com/forms/d/e/1FAIpQLSdglv6tbEmMm8mVhDerDp_Qsz6-ZIXWZDo77dy9Kw_TEqzlLA/viewform?fbclid=IwY2xjawPlVmBleHRuA2FlbQIxMABicmlkETBqTVFrSnozaEx4OG43SkpHc3J0YwZhcHBfaWQQMjIyMDM5MTc4ODIwMDg5MgABHmQLeaf_pqZuOB_tTatFiMJW4_VjLOnKJSVT09nX4py9WuEqEwZEdUKr6np9_aem_wA9jKr4A0BLPgekuxjjx4A", "_blank");
  };

  const openSecoundButton = () =>{
    window.open("https://docs.google.com/forms/d/e/1FAIpQLSdglv6tbEmMm8mVhDerDp_Qsz6-ZIXWZDo77dy9Kw_TEqzlLA/viewform?fbclid=IwY2xjawPlVmBleHRuA2FlbQIxMABicmlkETBqTVFrSnozaEx4OG43SkpHc3J0YwZhcHBfaWQQMjIyMDM5MTc4ODIwMDg5MgABHmQLeaf_pqZuOB_tTatFiMJW4_VjLOnKJSVT09nX4py9WuEqEwZEdUKr6np9_aem_wA9jKr4A0BLPgekuxjjx4A.google.com/forms/d/e/1FAIpQLSdglv6tbEmMm8mVhDerDp_Qsz6-ZIXWZDo77dy9Kw_TEqzlLA/viewform?fbclid=IwY2xjawPlVmBleHRuA2FlbQIxMABicmlkETBqTVFrSnozaEx4OG43SkpHc3J0YwZhcHBfaWQQMjIyMDM5MTc4ODIwMDg5MgABHmQLeaf_pqZuOB_tTatFiMJW4_VjLOnKJSVT09nX4py9WuEqEwZEdUKr6np9_aem_wA9jKr4A0BLPgekuxjjx4A", "_blank");

  }
  
    return(

    
    <>
   <div className="full-screen-container">
      <div className="glass-card">
        <button className="cool-btn" onClick={openFirstButton}>
          Въпросник за хомеопатична детокс терапия (ХДТ)
        </button>
        
        <button className="cool-btn" onClick={openSecoundButton}>
          Хомеопатичен въпросник
        </button>
      </div>
    </div>



    </>

    )
}

