import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';

// This path seems insane, should probably figure out a better way.
import { Api } from '../../../FuzzController/Models/Typescript/FuzzController'

import styles from './Endpoint.module.css'

export default function Endpoint() {
  const [state, setState] = useState([]);
  useEffect(() => {
    var client = new Api({baseUrl: "http://localhost:7175"});
    var results = client.endpoints.apiAllList().then(
          res => setState(res.data)
      )
  }, [])
  
  return (
    <>
      {state.map( d => <div>{d}</div>)}        
    </>
  );
}