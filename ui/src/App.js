import logo from './logo.svg';

import './App.css';
import { useState } from 'react';

import axios from 'axios';



function App() {
  
      const [totalCompetitorCommission, setTotalCompetitorCommission] = useState(0); 
      const [totalFcamaraCommission, setTotalFcamaraCommission] = useState(0); 

async function calculate(e){
  
  const requestData = {
      localSalesCount: e.target.localSalesCount.value, 
          foreignSalesCount: e.target.foreignSalesCount.value, 
          averageSaleAmount: e.target.averageSaleAmount.value
    };
    axios({
        method: 'POST',
        url: 'https://localhost:5000/Commision',
        data: requestData 

    })
      .then(res => {
        setTotalCompetitorCommission(res.data.competitorCommissionAmount);
        setTotalFcamaraCommission(res.data.fCamaraCommissionAmount)
      });
    
}



  return (
    <div className="App">
      <header className="App-header">
        <div>
        </div>
        {/* <form action={calculate}> */}
          <form onSubmit={e => {
            e.preventDefault();

              calculate(e);
}}>
          <label for="localSalesCount">Local Sales Count</label>  
          <input name="localSalesCount" /><br />

          <label for="foreignSalesCount">Foreign Sales Count</label>  
          <input name="foreignSalesCount" /><br />
          
          <label for="averageSaleAmount">Average Sale Amount</label>  
          <input name="averageSaleAmount" /><br />

          <button type="submit">Calculate</button>
        </form>
      </header>

      <div>
        <h3>Results</h3>
        <p>Total FCamara commission: {totalFcamaraCommission}</p>
        <p>Total FCamara commission: {totalCompetitorCommission}</p>
      </div>
    </div>
  );
}

export default App;
